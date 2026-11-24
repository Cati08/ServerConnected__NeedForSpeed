CREATE VIEW [PisteLista] AS
SELECT Id, Nome, TipoTerreno, Lunghezza
FROM Piste;
GO

CREATE VIEW [PilotiLista] AS
SELECT Id, Nome, Cognome
FROM Piloti;
GO

CREATE VIEW [MacchineLista] AS
SELECT Id, Nome, Tipo, Velocita, ConsumoCarburante,
       ModalitaNitro, VelocitaNitro, ConsumoNitro, IdPilota
FROM Macchine;
GO

CREATE VIEW [CampionatiLista] AS
SELECT Id, Nome, Durata, DataInizio
FROM Campionati;
GO

-- Risultati delle macchine sulle piste (ex PartecipaLista)
CREATE VIEW [MacchinePisteLista] AS
SELECT mp.Id,
       p.Nome  AS NomePista,
       m.Nome  AS NomeMacchina,
       m.Tipo,
       mp.SecondiTot,
       mp.Distanza,
       mp.Finita,
       mp.VelocitaMediaRegistrata,
       mp.ConsumoMedioRegistrato
FROM MacchinePiste mp
JOIN Piste    p ON p.Id = mp.IdPista
JOIN Macchine m ON m.Id = mp.IdMacchina;
GO

-- Macchine iscritte ai campionati (ex IscrittaALista)
CREATE VIEW [MacchineCampionatiLista] AS
SELECT mc.Id,
       c.Nome AS NomeCampionato,
       m.Nome AS NomeMacchina,
       m.Tipo,
       m.Velocita,
       m.ConsumoCarburante,
       m.ModalitaNitro,
       m.VelocitaNitro,
       m.ConsumoNitro
FROM MacchineCampionati mc
JOIN Campionati c ON c.Id = mc.IdCampionato
JOIN Macchine   m ON m.Id = mc.IdMacchina;
GO

-- Piste che compongono i campionati (ex FormatoDaLista)
CREATE VIEW [CampionatiPisteLista] AS
SELECT cp.Id,
       c.Nome AS NomeCampionato,
       p.Nome AS NomePista,
       p.TipoTerreno,
       p.Lunghezza
FROM CampionatiPiste cp
JOIN Campionati c ON c.Id = cp.IdCampionato
JOIN Piste      p ON p.Id = cp.IdPista;
GO


DROP VIEW PisteLista
DROP VIEW PilotiLista
DROP VIEW MacchineLista
DROP VIEW CampionatiLista
DROP VIEW PartecipaLista
DROP VIEW IscrittaALista
DROP VIEW FormatoDaLista