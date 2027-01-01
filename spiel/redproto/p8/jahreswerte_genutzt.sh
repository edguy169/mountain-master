#!/bin/sh
# Jeder Wert nach Jahr (spiel/kern/Welt/Weltjahr.cs): Wer liest ihn außerhalb der Datei? (Aufruf im Wurzelordner)
for n in $(grep -oP '^\s*public [\w<>\[\]?]+ \K\w+(?= \{ get; \})' spiel/kern/Welt/Weltjahr.cs); do
  s=$(grep -rnw "$n" spiel/kern --include=*.cs | grep -v '/Welt/Weltjahr.cs' | grep -v '/Karriere/' | wc -l)
  k=$(grep -rnw "$n" spiel/kern/Karriere --include=*.cs | wc -l)
  t=$(grep -rnw "$n" spiel/kern.tests --include=*.cs | wc -l)
  printf '%s\tspiel=%s\tkarriere=%s\tpruefungen=%s\n' "$n" "$s" "$k" "$t"
done
