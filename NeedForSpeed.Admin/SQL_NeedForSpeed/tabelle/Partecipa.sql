CREATE TABLE MacchinePiste(
	SecondiTot INT NOT NULL,
	Finita BIT NOT NULL,
	Distanza FLOAT NOT NULL,
	VelocitaMediaRegistrata FLOAT NOT NULL,
	ConsumoMedioRegistrato FLOAT NOT NULL,

	NomeP VARCHAR(20) NOT NULL,

	NomeM VARCHAR(30) NOT NULL, 
	Tipo VARCHAR(20) NOT NULL, 
	Velocita FLOAT NOT NULL, 
	ConsumoCarburante FLOAT NOT NULL, 
	VelocitaNitro FLOAT NOT NULL, 
	ConsumoNitro FLOAT NOT NULL,

	Id UniqueIdentifier default newid() PRIMARY KEY,
	FOREIGN KEY (NomeP) REFERENCES Piste(Nome),
	FOREIGN KEY (NomeM, Tipo, Velocita, ConsumoCarburante, VelocitaNitro, ConsumoNitro) REFERENCES Macchine(Nome, Tipo, Velocita, ConsumoCarburante, VelocitaNitro, ConsumoNitro)

);
