: prime-detector ( n -- n )
  dup 2 DO
    dup i mod 0 = IF
      CR dup . ." IS NOT PRIME"
      LEAVE
    ENDIF
  LOOP ;
  CR dup . ." IS PRIME"
