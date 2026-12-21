"""Der eigene Würfel des Spiels (P325). Python und C# (spiel/kern/Zufall.cs) liefern bei gleicher Startzahl genau dieselben Zahlen.

Aufbau
- Grundlage ist der Mersenne Twister MT19937, den Python selbst eingebaut hat (schnell, in C geschrieben). Genutzt werden nur
  random() und getrandbits(). Beide sind seit Python 2.3 unverändert und in C# nachgebaut.
- Die Startzahl wird so in den Würfel gelegt wie bei Python: eine ganze Zahl über die Beträge ihrer 32-Bit-Stücke, ein Text
  über die Bytes des Texts plus deren SHA-512. So bleiben die Ergebnisse der alten Proben mit random.Random gleich.
- Alles darüber (uniform, randint, randrange, choice, choices, sample, shuffle, gauss) steht hier und in C# Zeile für Zeile
  gleich. Es hängt nicht an Pythons eigenen Rechenwegen und ändert sich nicht, wenn Python sie ändert.
- gauss nutzt nur Rechnen und Wurzel, dazu einen eigenen Logarithmus (ln). Pythons log, sin und cos können je nach Rechner in der
  letzten Stelle abweichen, das hätte C# und Python auseinanderlaufen lassen.
- Dass es gleich bleibt, prüft zufall_probe.py (100.000 Würfe je Aufruf) und der Vergleich in spiel/kern.tests.

Aufrufe wie bei random.Random: seed, random, uniform, randint, randrange, getrandbits, choice, choices (mit Gewichten oder
cum_weights), sample, shuffle, gauss, getstate, setstate. Dazu für Reihen: zahlen(n), gaussreihe(n), ganze(lo, hi, n).
"""
import hashlib
import math
import random
from bisect import bisect

LN2 = 0.6931471805599453
SQRT_HALB = 0.7071067811865476
ATANH_GLIEDER = 18
_KEHRWERT = [1.0 / (2 * k + 1) for k in range(ATANH_GLIEDER + 1)]


def ln(x):
    """Natürlicher Logarithmus nur mit +, -, *, / und Bitzugriff. In C# identisch (Zufall.Ln). Nur für x > 0."""
    if not (x > 0.0) or x == math.inf:
        raise ValueError('ln nur für endliche Zahlen über 0')
    m, e = math.frexp(x)          # x = m * 2**e mit 0.5 <= m < 1, beide Werte genau
    if m < SQRT_HALB:
        m *= 2.0
        e -= 1
    s = (m - 1.0) / (m + 1.0)
    s2 = s * s
    p = _KEHRWERT[ATANH_GLIEDER]
    for k in range(ATANH_GLIEDER - 1, -1, -1):
        p = p * s2 + _KEHRWERT[k]
    return e * LN2 + 2.0 * s * p


def startzahl(a):
    """Ganze Zahl, Text oder Bytes in die ganze Zahl, die der Würfel als Start nimmt (wie random.seed bei Python, Version 2)."""
    if isinstance(a, str):
        a = a.encode('utf-8')
    if isinstance(a, (bytes, bytearray)):
        a = bytes(a)
        a = int.from_bytes(a + hashlib.sha512(a).digest(), 'big')
    elif not isinstance(a, int):
        raise TypeError('Startzahl muss eine ganze Zahl, ein Text oder Bytes sein')
    return abs(int(a))


class Zufall:
    __slots__ = ('_r', '_g', 'random', 'getrandbits')

    def __init__(self, start=0):
        self._r = random.Random()
        self.random = self._r.random              # 53 Bit, aus zwei 32-Bit-Zahlen (genrand_res53)
        self.getrandbits = self._r.getrandbits    # 1 bis 64 Bit, erstes 32-Bit-Stück ist das niedrigste
        self._g = None
        self.seed(start)

    def seed(self, start=0):
        self._r.seed(startzahl(start))
        self._g = None

    # ---- Zustand -------------------------------------------------------------------------------------------------
    def getstate(self):
        """Stand des Würfels als einfaches Verzeichnis (für den Spielstand). Gegenstück in C#: Zufall.Zustand."""
        _, t, _ = self._r.getstate()
        return {'art': 'mt19937', 'pos': t[624], 'z': list(t[:624]), 'gauss': None if self._g is None else float(self._g)}

    def setstate(self, z):
        if z.get('art') != 'mt19937' or len(z['z']) != 624 or not 0 <= z['pos'] <= 624:
            raise ValueError('Würfelstand passt nicht')
        self._r.setstate((3, tuple(int(v) for v in z['z']) + (int(z['pos']),), None))
        self._g = None if z.get('gauss') is None else float(z['gauss'])

    # ---- ganze Zahlen --------------------------------------------------------------------------------------------
    def _unter(self, n):
        """Gleichverteilt 0 bis n-1 (n >= 1). Wie random._randbelow_with_getrandbits."""
        if n < 1:
            raise ValueError('Bereich ist leer')
        k = n.bit_length()
        r = self.getrandbits(k)
        while r >= n:
            r = self.getrandbits(k)
        return r

    def randrange(self, start, stop=None, step=1):
        if stop is None:
            start, stop = 0, start
        if step == 1:
            breite = stop - start
            if breite <= 0:
                raise ValueError('Bereich ist leer')
            return start + self._unter(breite)
        if step > 0:
            n = (stop - start + step - 1) // step
        elif step < 0:
            n = (stop - start + step + 1) // step
        else:
            raise ValueError('step darf nicht 0 sein')
        if n <= 0:
            raise ValueError('Bereich ist leer')
        return start + step * self._unter(n)

    def randint(self, a, b):
        return self.randrange(a, b + 1)

    # ---- Kommazahlen ---------------------------------------------------------------------------------------------
    def uniform(self, a, b):
        return a + (b - a) * self.random()

    def triangular(self, low=0.0, high=1.0, mode=None):
        """Dreiecksverteilung wie bei Python, mit der Mitte (mode) oder ohne (dann genau zwischen low und high)."""
        u = self.random()
        c = 0.5 if mode is None else (mode - low) / (high - low) if high != low else 0.5
        if high == low:
            return low
        if u > c:
            u = 1.0 - u
            c = 1.0 - c
            low, high = high, low
        return low + (high - low) * math.sqrt(u * c)

    def gauss(self, mu=0.0, sigma=1.0):
        """Normalverteilung nach Marsaglia (Polarform). Je zwei Zahlen aus einem Durchgang, die zweite wird aufgehoben."""
        z = self._g
        self._g = None
        if z is None:
            rnd = self.random
            while True:
                u = 2.0 * rnd() - 1.0
                v = 2.0 * rnd() - 1.0
                s = u * u + v * v
                if 0.0 < s < 1.0:
                    break
            f = math.sqrt(-2.0 * ln(s) / s)
            self._g = v * f
            z = u * f
        return mu + z * sigma

    # ---- Auswahl -------------------------------------------------------------------------------------------------
    def choice(self, seq):
        if not len(seq):
            raise IndexError('Cannot choose from an empty sequence')
        return seq[self._unter(len(seq))]

    def choices(self, population, weights=None, *, cum_weights=None, k=1):
        n = len(population)
        rnd = self.random
        if cum_weights is None:
            if weights is None:
                n += 0.0
                return [population[int(rnd() * n)] for _ in range(k)]
            if len(weights) != n:
                raise ValueError('Die Zahl der Gewichte passt nicht zur Auswahl')
            cum_weights = []
            summe = 0
            for w in weights:
                summe += w
                cum_weights.append(summe)
        elif weights is not None:
            raise TypeError('Gewichte und cum_weights zugleich geht nicht')
        if len(cum_weights) != n:
            raise ValueError('Die Zahl der Gewichte passt nicht zur Auswahl')
        total = cum_weights[-1] + 0.0
        if not total > 0.0 or total == math.inf:
            raise ValueError('Summe der Gewichte muss über 0 und endlich sein')
        hi = n - 1
        return [population[bisect(cum_weights, rnd() * total, 0, hi)] for _ in range(k)]

    def shuffle(self, x):
        for i in range(len(x) - 1, 0, -1):
            j = self._unter(i + 1)
            x[i], x[j] = x[j], x[i]

    def sample(self, population, k):
        """Wie random.sample ohne counts: kleine Mengen über eine Liste, große über eine Menge schon gezogener Plätze."""
        n = len(population)
        if not 0 <= k <= n:
            raise ValueError('Mehr gezogen als da ist oder k kleiner 0')
        result = [None] * k
        setsize = 21
        if k > 5:
            m = 0
            while 4 ** m < k * 3:
                m += 1
            setsize += 4 ** m
        if n <= setsize:
            pool = list(population)
            for i in range(k):
                j = self._unter(n - i)
                result[i] = pool[j]
                pool[j] = pool[n - i - 1]
        else:
            gezogen = set()
            for i in range(k):
                j = self._unter(n)
                while j in gezogen:
                    j = self._unter(n)
                gezogen.add(j)
                result[i] = population[j]
        return result

    # ---- Reihen (statt numpy-Zufall) --------------------------------------------------------------------------------
    def zahlen(self, n):
        """n mal random(), als Liste."""
        rnd = self.random
        return [rnd() for _ in range(n)]

    def gaussreihe(self, n, mu=0.0, sigma=1.0):
        g = self.gauss
        return [g(mu, sigma) for _ in range(n)]

    def ganze(self, lo, hi, n):
        """n mal randint(lo, hi), als Liste."""
        return [self.randint(lo, hi) for _ in range(n)]
