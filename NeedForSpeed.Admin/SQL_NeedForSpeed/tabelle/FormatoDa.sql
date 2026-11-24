CREATE TABLE CampionatiPiste (
    NomeC VARCHAR(30) NOT NULL,
    NomeP VARCHAR(20) NOT NULL,
    Id UniqueIdentifier default newid() PRIMARY KEY,

    FOREIGN KEY (NomeC) REFERENCES Campionati(Nome),
    FOREIGN KEY (NomeP) REFERENCES Piste(Nome)
);