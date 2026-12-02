: prime-detector ( n -- bool )
  dup dup 1 + 2 / DO
    dup .
    i .
    dup i mod .
    dup i mod 0 = IF
      CR i . ." IS A FACTOR, SO THE NUMBER ISN'T PRIME"
    ENDIF
  LOOP ;
