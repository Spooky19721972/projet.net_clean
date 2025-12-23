BEGIN TRANSACTION

--
-- Database: `Assurances`
--

-- --------------------------------------------------------

--
-- Table structure for table `Clients`
--

CREATE TABLE Clients (
  IdClient int NOT NULL IDENTITY,
  Nom varchar(50) NOT NULL,
  Prenom varchar(50) NOT NULL,
  Adresse varchar(50) NOT NULL,
  Ville varchar(50) NOT NULL,
  PRIMARY KEY (IdClient)
);

-- --------------------------------------------------------

--
-- Table structure for table `Contrats`
--

CREATE TABLE Contrats (
  IdContrat int NOT NULL IDENTITY,
  DateSouscription date NOT NULL,
  DateEcheance date NOT NULL,
  IdClient int NOT NULL,
  IdFormule int NOT NULL,
  PRIMARY KEY (IdContrat)
) ;

-- --------------------------------------------------------

--
-- Table structure for table `Correspondants`
--

CREATE TABLE Correspondants (
  IdCorrespondant int NOT NULL IDENTITY,
  NomCorrespondant varchar(50) NOT NULL,
  Telephone varchar(10) NOT NULL,
  PRIMARY KEY (IdCorrespondant)
) ;

-- --------------------------------------------------------

--
-- Table structure for table `Couvertures`
--

CREATE TABLE Couvertures (
  IdFormule int NOT NULL,
  IdGarantie int NOT NULL,
  Plafond float NOT NULL,
  Franchise float NOT NULL,
  PRIMARY KEY (IdFormule,IdGarantie)
) ;

-- --------------------------------------------------------

--
-- Table structure for table `DossiersSinistres`
--

CREATE TABLE DossiersSinistres (
  IdDossierSinistre int NOT NULL IDENTITY,
  DateCouverture date NOT NULL,
  DateCloture date NOT NULL,
  Indemnites float NOT NULL,
  IdCorrespondant int NOT NULL,
  IdExpert int NOT NULL,
  IdContrat int NOT NULL,
  PRIMARY KEY (IdDossierSinistre)
) ;

-- --------------------------------------------------------

--
-- Table structure for table `Experts`
--

CREATE TABLE Experts (
  IdExpert int NOT NULL IDENTITY,
  NomExpert varchar(50) NOT NULL,
  Telephone varchar(10) NOT NULL,
  PRIMARY KEY (IdExpert)
) ;

-- --------------------------------------------------------

--
-- Table structure for table `Formules`
--

CREATE TABLE Formules (
  IdFormule int NOT NULL IDENTITY,
  Libelle varchar(50) NOT NULL,
  PRIMARY KEY (IdFormule)
);

-- --------------------------------------------------------

--
-- Table structure for table `Garanties`
--

CREATE TABLE Garanties (
  IdGarantie int NOT NULL IDENTITY,
  Libelle varchar(50) NOT NULL,
  PRIMARY KEY (IdGarantie)
) ;

-- --------------------------------------------------------

--
-- Table structure for table `Interventions`
--

CREATE TABLE Interventions (
  IdDossierIntervention int NOT NULL,
  DateIntervention date NOT NULL,
  PRIMARY KEY (IdDossierIntervention,DateIntervention)
) ;

-- Constraints for table `Contrats`
--
ALTER TABLE Contrats
  ADD CONSTRAINT contrats_ibfk_1 FOREIGN KEY (IdFormule) REFERENCES Formules(IdFormule);
  
ALTER TABLE Contrats
  ADD CONSTRAINT contrats_ibfk_2 FOREIGN KEY (IdClient) REFERENCES Clients(IdClient);

--
-- Constraints for table `Couvertures`
--
ALTER TABLE Couvertures
  ADD CONSTRAINT couvertures_ibfk_1 FOREIGN KEY (IdFormule) REFERENCES Formules (IdFormule);

ALTER TABLE Couvertures
  ADD CONSTRAINT couvertures_ibfk_2 FOREIGN KEY (IdGarantie) REFERENCES Garanties (IdGarantie);

--
-- Constraints for table `DossiersSinistres`
--
ALTER TABLE DossiersSinistres
  ADD CONSTRAINT dossierssinistres_ibfk_1 FOREIGN KEY (IdContrat) REFERENCES Contrats (IdContrat);

ALTER TABLE DossiersSinistres
  ADD CONSTRAINT dossierssinistres_ibfk_2 FOREIGN KEY (IdExpert) REFERENCES Experts (IdExpert);

ALTER TABLE DossiersSinistres
  ADD CONSTRAINT dossierssinistres_ibfk_3 FOREIGN KEY (IdCorrespondant) REFERENCES Correspondants (IdCorrespondant);

--
-- Constraints for table `Interventions`
--
ALTER TABLE Interventions
  ADD CONSTRAINT interventions_ibfk_1 FOREIGN KEY (IdDossierIntervention) REFERENCES DossiersSinistres (IdDossierSinistre);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
