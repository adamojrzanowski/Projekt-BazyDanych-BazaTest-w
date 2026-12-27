-- Weryfikacja obiektow etapu 4b
SELECT ROUTINENAME AS procedura, ROUTINETYPE AS typ, CREATE_TIME AS utworzono
FROM SYSCAT.ROUTINES
WHERE ROUTINESCHEMA = CURRENT SCHEMA AND ROUTINENAME LIKE 'SP\_%' ESCAPE '\'
ORDER BY ROUTINENAME;

SELECT TRIGNAME AS wyzwalacz, TABNAME AS tabela, TRIGTIME AS moment, TRIGEVENT AS zdarzenie
FROM SYSCAT.TRIGGERS
WHERE TRIGSCHEMA = CURRENT SCHEMA
ORDER BY TRIGNAME;

-- Po demonstracjach z ROLLBACK nie powinno byc sladow danych DEMO ani zmienionych statusow
SELECT (SELECT COUNT(*) FROM PYTANIE WHERE tresc LIKE 'DEMO-%') AS pytania_demo,
       (SELECT COUNT(*) FROM TEST WHERE kod LIKE 'DEMO-%') AS testy_demo,
       (SELECT COUNT(*) FROM UZYTKOWNIK WHERE login LIKE 'demo_%') AS uzytkownicy_demo,
       (SELECT COUNT(*) FROM PODEJSCIE WHERE id_podejscia = 12 AND status = 'ROZPOCZETE') AS podejscie_12_rozpoczete,
       (SELECT COUNT(*) FROM PYTANIE WHERE id_pytania = 45) AS pytanie_45_istnieje,
       (SELECT COUNT(*) FROM TEST WHERE kod = 'PRJ-KOL') AS test_prj_istnieje
FROM SYSIBM.SYSDUMMY1;
