: prime-detector ( n -- bool )
  dup 2 DO
    dup i mod 0 = IF
      CR . ." IS NOT PRIME"
      LEAVE
    ENDIF
  LOOP ;
  CR . ." IS PRIME"
