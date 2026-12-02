: prime-detector ( n -- bool )
  dup 1 + 2 / 0 DO
    dup .
    i .
    dup i mod .
    dup i mod 0 = IF
      CR i . ." IS A FACTOR, SO THE NUMBER ISN'T PRIME"
    ENDIF
  LOOP ;
