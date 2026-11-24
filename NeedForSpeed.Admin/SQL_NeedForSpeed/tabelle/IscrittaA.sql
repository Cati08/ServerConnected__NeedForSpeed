CREATE TABLE MacchineCampionati (
    
    NomeC VARCHAR(30) NOT NULL,

    NomeM VARCHAR(30) NOT NULL,
    Tipo VARCHAR(20) NOT NULL,
    VelocitaM FLOAT NOT NULL,
    ConsumoCarburante FLOAT NOT NULL,
    VelocitaNitro FLOAT NOT NULL,
    ConsumoNitro FLOAT NOT NULL,
	Id UniqueIdentifier default newid() PRIMARY KEY,

    FOREIGN KEY (NomeC) REFERENCES Campionati(Nome),
    FOREIGN KEY (NomeM, Tipo, VelocitaM, ConsumoCarburante, VelocitaNitro, ConsumoNitro)   REFERENCES Macchine(Nome, Tipo, Velocita, ConsumoCarburante, VelocitaNitro, ConsumoNitro)
    
);

