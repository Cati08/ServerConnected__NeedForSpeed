-- =============================================
-- SCRIPT COMPLETO (tabelle vuote)
-- Ordine: Piste, Piloti, Macchine, Campionati,
-- MacchineCampionati, CampionatiPiste, MacchinePiste
-- =============================================


-- =============================================
-- 1. PISTE
-- =============================================

INSERT INTO Piste (Nome, Lunghezza, TipoTerreno)
VALUES
('Monza', 5793, 'Asfalto'),
('Silverstone', 5891, 'Asfalto'),
('Monte Carlo', 3337, 'Asfalto'),
('Rally Sardegna', 4500, 'Terra'),
('Nurburgring', 5148, 'Asfalto'),
('Spa-Francorchamps', 7004, 'Asfalto'),
('Suzuka', 5807, 'Asfalto'),
('Rally Finlandia', 6200, 'Terra');


-- =============================================
-- 2. PILOTI
-- =============================================

INSERT INTO Piloti (Nome, Cognome)
VALUES
('Mattia', 'Catino'),
('Luca', 'Rossi'),
('Marco', 'Bianchi'),
('Andrea', 'Verdi'),
('Alessandro', 'Neri');


-- =============================================
-- 3. RECUPERO ID PILOTI
-- =============================================

DECLARE @Pilota1 UNIQUEIDENTIFIER = (SELECT Id FROM Piloti WHERE Nome = 'Mattia' AND Cognome = 'Catino');
DECLARE @Pilota2 UNIQUEIDENTIFIER = (SELECT Id FROM Piloti WHERE Nome = 'Luca' AND Cognome = 'Rossi');
DECLARE @Pilota3 UNIQUEIDENTIFIER = (SELECT Id FROM Piloti WHERE Nome = 'Marco' AND Cognome = 'Bianchi');
DECLARE @Pilota4 UNIQUEIDENTIFIER = (SELECT Id FROM Piloti WHERE Nome = 'Andrea' AND Cognome = 'Verdi');
DECLARE @Pilota5 UNIQUEIDENTIFIER = (SELECT Id FROM Piloti WHERE Nome = 'Alessandro' AND Cognome = 'Neri');


-- =============================================
-- 4. MACCHINE
-- =============================================

INSERT INTO Macchine (
    Nome, Tipo, ColorName, ColorValue,
    Velocita, SaluteMaxGomme, TempoRicaricaGomme,
    ConsumoGomme, CarburanteMax, ConsumoCarburante,
    TempoRicaricaCarburante, ModalitaNitro,
    VelocitaNitro, ConsumoNitro, IdPilota
)
VALUES
('Ferrari F40', 'Sportiva', 'Rosso', '#FF0000',
 320, 100, 180, 2.5, 200, 3.5, 60, 2, 400, 5, @Pilota1),

('Lamborghini Huracan', 'Supercar', 'Giallo', '#FFFF00',
 340, 100, 180, 3.0, 200, 4.0, 60, 3, 430, 6, @Pilota2),

('Porsche 911', 'Sportiva', 'Blu', '#0000FF',
 300, 100, 180, 2.0, 200, 3.0, 60, 1, 370, 4, @Pilota3),

('McLaren P1', 'Hypercar', 'Arancione', '#FFA500',
 350, 100, 180, 3.5, 200, 4.5, 60, 4, 450, 8, @Pilota4),

('Nissan GT-R', 'Sportiva', 'Nero', '#000000',
 310, 100, 180, 2.8, 200, 3.8, 60, 2, 390, 5, @Pilota5),

('Audi R8', 'Supercar', 'Grigio', '#808080',
 330, 100, 180, 2.7, 200, 3.9, 60, 3, 415, 6, @Pilota1),

('Ford Focus RS', 'Rally', 'Verde', '#008000',
 200, 100, 180, 3.2, 200, 3.6, 60, 2, 260, 4, @Pilota2);


-- =============================================
-- 5. CAMPIONATI
-- =============================================

INSERT INTO Campionati (Nome, Durata, DataInizio)
VALUES
('Campionato Primavera', 30, '2026-03-01'),
('Supercar Championship', 60, '2026-04-01'),
('Rally Championship', 45, '2026-05-01'),
('Campionato Estate', 40, '2026-06-01'),
('Sterrato Cup', 50, '2026-07-01');


-- =============================================
-- 6. RECUPERO ID CAMPIONATI
-- =============================================

DECLARE @Campionato1 UNIQUEIDENTIFIER = (SELECT Id FROM Campionati WHERE Nome = 'Campionato Primavera');
DECLARE @Campionato2 UNIQUEIDENTIFIER = (SELECT Id FROM Campionati WHERE Nome = 'Supercar Championship');
DECLARE @Campionato3 UNIQUEIDENTIFIER = (SELECT Id FROM Campionati WHERE Nome = 'Rally Championship');
DECLARE @Campionato4 UNIQUEIDENTIFIER = (SELECT Id FROM Campionati WHERE Nome = 'Campionato Estate');
DECLARE @Campionato5 UNIQUEIDENTIFIER = (SELECT Id FROM Campionati WHERE Nome = 'Sterrato Cup');


-- =============================================
-- 7. MACCHINE CAMPIONATI
-- =============================================

INSERT INTO MacchineCampionati (IdCampionato, IdMacchina)
SELECT @Campionato1, Id FROM Macchine WHERE Nome IN ('Ferrari F40', 'Porsche 911');

INSERT INTO MacchineCampionati (IdCampionato, IdMacchina)
SELECT @Campionato2, Id FROM Macchine WHERE Nome IN ('Lamborghini Huracan', 'McLaren P1');

INSERT INTO MacchineCampionati (IdCampionato, IdMacchina)
SELECT @Campionato3, Id FROM Macchine WHERE Nome IN ('Nissan GT-R', 'Ferrari F40');

INSERT INTO MacchineCampionati (IdCampionato, IdMacchina)
SELECT @Campionato4, Id FROM Macchine WHERE Nome IN ('Audi R8', 'Porsche 911');

INSERT INTO MacchineCampionati (IdCampionato, IdMacchina)
SELECT @Campionato5, Id FROM Macchine WHERE Nome IN ('Ford Focus RS', 'Nissan GT-R');


-- =============================================
-- 8. CAMPIONATI PISTE
-- =============================================

INSERT INTO CampionatiPiste (IdCampionato, IdPista)
SELECT @Campionato1, Id FROM Piste WHERE Nome IN ('Monza', 'Silverstone');

INSERT INTO CampionatiPiste (IdCampionato, IdPista)
SELECT @Campionato2, Id FROM Piste WHERE Nome IN ('Monte Carlo', 'Monza');

INSERT INTO CampionatiPiste (IdCampionato, IdPista)
SELECT @Campionato3, Id FROM Piste WHERE Nome IN ('Rally Sardegna', 'Nurburgring');

INSERT INTO CampionatiPiste (IdCampionato, IdPista)
SELECT @Campionato4, Id FROM Piste WHERE Nome IN ('Spa-Francorchamps', 'Suzuka');

INSERT INTO CampionatiPiste (IdCampionato, IdPista)
SELECT @Campionato5, Id FROM Piste WHERE Nome IN ('Rally Finlandia', 'Rally Sardegna');


-- =============================================
-- 9. MACCHINE PISTE (risultati dei giri)
-- Distanza in metri, VelMedia in km/h
-- Finita = 0 -> giro non completato
-- =============================================

DECLARE @Risultati TABLE (
    NomePista    VARCHAR(32),
    NomeMacchina VARCHAR(30),
    SecondiTot   INT,
    Finita       BIT,
    Distanza     FLOAT,
    VelMedia     FLOAT,
    ConsumoMedio FLOAT
);

INSERT INTO @Risultati (NomePista, NomeMacchina, SecondiTot, Finita, Distanza, VelMedia, ConsumoMedio)
VALUES
-- Campionato Primavera
('Monza',             'Ferrari F40',         84,  1, 5793, 250, 3.4),
('Monza',             'Porsche 911',         93,  1, 5793, 225, 2.9),
('Silverstone',       'Ferrari F40',         87,  1, 5891, 245, 3.4),
('Silverstone',       'Porsche 911',         96,  1, 5891, 220, 2.9),

-- Supercar Championship
('Monte Carlo',       'Lamborghini Huracan', 63,  1, 3337, 190, 3.9),
('Monte Carlo',       'McLaren P1',          62,  1, 3337, 195, 4.4),
('Monza',             'Lamborghini Huracan', 76,  1, 5793, 275, 3.9),
('Monza',             'McLaren P1',          50,  0, 3200, 230, 4.6),

-- Rally Championship
('Rally Sardegna',    'Nissan GT-R',        116,  1, 4500, 140, 3.7),
('Rally Sardegna',    'Ferrari F40',         62,  0, 2100, 122, 3.6),
('Nurburgring',       'Nissan GT-R',         90,  1, 5148, 205, 3.7),
('Nurburgring',       'Ferrari F40',         79,  1, 5148, 235, 3.4),

-- Campionato Estate
('Spa-Francorchamps', 'Audi R8',             99,  1, 7004, 255, 3.8),
('Spa-Francorchamps', 'Porsche 911',        117,  1, 7004, 215, 2.9),
('Suzuka',            'Audi R8',             85,  1, 5807, 245, 3.8),
('Suzuka',            'Porsche 911',        100,  1, 5807, 210, 2.9),

-- Sterrato Cup
('Rally Finlandia',   'Ford Focus RS',      149,  1, 6200, 150, 3.5),
('Rally Finlandia',   'Nissan GT-R',        165,  1, 6200, 135, 3.7),
('Rally Sardegna',    'Ford Focus RS',      109,  1, 4500, 148, 3.5);

INSERT INTO MacchinePiste (SecondiTot, Finita, Distanza, VelocitaMediaRegistrata, ConsumoMedioRegistrato, IdPista, IdMacchina)
SELECT r.SecondiTot, r.Finita, r.Distanza, r.VelMedia, r.ConsumoMedio, p.Id, m.Id
FROM @Risultati r
JOIN Piste    p ON p.Nome = r.NomePista
JOIN Macchine m ON m.Nome = r.NomeMacchina;


-- =============================================
-- CONTROLLI
-- =============================================

SELECT * FROM Piste;
SELECT * FROM Piloti;
SELECT * FROM Macchine;
SELECT * FROM Campionati;
SELECT * FROM MacchineCampionati;
SELECT * FROM CampionatiPiste;
SELECT * FROM MacchinePiste;