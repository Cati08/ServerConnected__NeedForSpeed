CREATE TABLE Macchine (
    Nome VARCHAR(30) NOT NULL,
    Tipo VARCHAR(20) NOT NULL,
    ColorName VARCHAR(20) NOT NULL,
    ColorValue VARCHAR(10) NOT NULL,
    Velocita FLOAT NOT NULL,
    SaluteMaxGomme FLOAT NOT NULL DEFAULT 100,
    TempoRicaricaGomme FLOAT NOT NULL DEFAULT 180,
    ConsumoGomme FLOAT NOT NULL,
    CarburanteMax FLOAT NOT NULL DEFAULT 200,
    ConsumoCarburante FLOAT NOT NULL,
    TempoRicaricaCarburante FLOAT NOT NULL DEFAULT 60,
    ModalitaNitro INT NOT NULL CHECK (ModalitaNitro BETWEEN 1 AND 4),
    VelocitaNitro FLOAT NOT NULL,
    ConsumoNitro FLOAT NOT NULL,
    IdPilota UniqueIdentifier NOT NULL,
    Id UniqueIdentifier default newid() PRIMARY KEY,

    FOREIGN KEY (IdPilota) REFERENCES Piloti(Id)
);

DROP TABLE Partecipa
DROP TABLE FormatoDa
DROP TABLE IscrittaA
DROP TABLE Campionati
DROP TABLE Macchine
DROP TABLE Piloti
DROP TABLE Piste




