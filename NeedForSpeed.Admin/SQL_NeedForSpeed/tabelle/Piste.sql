CREATE TABLE Piste(
	Nome VARCHAR(32),
	Lunghezza INT NOT NULL,
	TipoTerreno VARCHAR(32) NOT NULL,
	Id UniqueIdentifier default newid() PRIMARY KEY

);
