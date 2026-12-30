/* =========================================================
   MathEasyDB - Base de données de l'application MathEasy
   Exercice 3 - Q3 : création de la base sous SQL Server
   Tables : Etudiants, Chapitres, Exercices, Tentatives, Reponses
   ========================================================= */

IF DB_ID('MathEasyDB') IS NULL
    CREATE DATABASE MathEasyDB;
GO

USE MathEasyDB;
GO

/* ---------- Suppression (pour pouvoir relancer le script) ---------- */
DROP PROCEDURE IF EXISTS dbo.RechercherUneTable;
DROP TABLE IF EXISTS dbo.Reponses;
DROP TABLE IF EXISTS dbo.Tentatives;
DROP TABLE IF EXISTS dbo.Exercices;
DROP TABLE IF EXISTS dbo.Chapitres;
DROP TABLE IF EXISTS dbo.Etudiants;
GO

/* ---------- Tables ---------- */
CREATE TABLE dbo.Etudiants (
    EtudiantId      INT IDENTITY(1,1) PRIMARY KEY,
    Nom             NVARCHAR(100) NOT NULL,
    Prenom          NVARCHAR(100) NOT NULL,
    Email           NVARCHAR(150) NOT NULL UNIQUE,
    Niveau          NVARCHAR(50)  NOT NULL,          -- ex : Lycée, Bac, Licence
    DateInscription DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);

CREATE TABLE dbo.Chapitres (
    ChapitreId  INT IDENTITY(1,1) PRIMARY KEY,
    Titre       NVARCHAR(150) NOT NULL,
    Domaine     NVARCHAR(50)  NOT NULL               -- Algèbre, Fonctions, Calcul, Géométrie, Probabilités
                CHECK (Domaine IN (N'Algèbre', N'Fonctions', N'Calcul', N'Géométrie', N'Probabilités')),
    Description NVARCHAR(500) NULL,
    Ordre       INT NOT NULL DEFAULT 1
);

CREATE TABLE dbo.Exercices (
    ExerciceId     INT IDENTITY(1,1) PRIMARY KEY,
    ChapitreId     INT NOT NULL
                   REFERENCES dbo.Chapitres(ChapitreId) ON DELETE CASCADE,
    Enonce         NVARCHAR(1000) NOT NULL,
    ReponseCorrecte NVARCHAR(200) NOT NULL,
    Difficulte     TINYINT NOT NULL DEFAULT 1 CHECK (Difficulte BETWEEN 1 AND 5),
    Points         INT NOT NULL DEFAULT 1
);

CREATE TABLE dbo.Tentatives (
    TentativeId INT IDENTITY(1,1) PRIMARY KEY,
    EtudiantId  INT NOT NULL
                REFERENCES dbo.Etudiants(EtudiantId) ON DELETE CASCADE,
    ChapitreId  INT NOT NULL
                REFERENCES dbo.Chapitres(ChapitreId),
    DateDebut   DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    DateFin     DATETIME2 NULL,
    Score       DECIMAL(5,2) NULL
);

CREATE TABLE dbo.Reponses (
    ReponseId     INT IDENTITY(1,1) PRIMARY KEY,
    TentativeId   INT NOT NULL
                  REFERENCES dbo.Tentatives(TentativeId) ON DELETE CASCADE,
    ExerciceId    INT NOT NULL
                  REFERENCES dbo.Exercices(ExerciceId),
    ReponseDonnee NVARCHAR(200) NOT NULL,
    EstCorrecte   BIT NOT NULL DEFAULT 0,
    DateReponse   DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO

/* ---------- Données de test ---------- */
INSERT INTO dbo.Etudiants (Nom, Prenom, Email, Niveau) VALUES
 (N'Bouhtit', N'Ahmed', N'ahmed.bouhtit@matheasy.test', N'Licence'),
 (N'Alaoui',  N'Maya',  N'maya.alaoui@matheasy.test',   N'Lycée');

INSERT INTO dbo.Chapitres (Titre, Domaine, Description, Ordre) VALUES
 (N'Nombres complexes',            N'Algèbre',   N'Forme algébrique, module, argument', 1),
 (N'Étude d''une fonction',        N'Fonctions', N'Domaine, parité, courbe',            2),
 (N'Fonction parabolique',         N'Fonctions', N'Sommet, axe de symétrie, variations', 3);

INSERT INTO dbo.Exercices (ChapitreId, Enonce, ReponseCorrecte, Difficulte, Points) VALUES
 (1, N'Calculer le module de z = 3 - 4i',                 N'5',      1, 2),
 (2, N'Quelle est la parité de f(x) = x³ ?',              N'impaire', 1, 1),
 (3, N'Sommet de f(x) = x² - 4x + 3 ?',                   N'(2;-1)', 2, 3);

INSERT INTO dbo.Tentatives (EtudiantId, ChapitreId, DateFin, Score) VALUES
 (1, 1, SYSDATETIME(), 100),
 (2, 3, SYSDATETIME(), 0);

INSERT INTO dbo.Reponses (TentativeId, ExerciceId, ReponseDonnee, EstCorrecte) VALUES
 (1, 1, N'5',     1),
 (2, 3, N'(2;1)', 0);
GO

/* ---------- Procédure stockée utilisée à l'exercice 3 - Q5 ---------- */
CREATE PROCEDURE dbo.RechercherUneTable
    @NomTable SYSNAME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TABLE_SCHEMA, TABLE_NAME, TABLE_TYPE
    FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_NAME LIKE '%' + @NomTable + '%'
    ORDER BY TABLE_NAME;
END;
GO

/* ---------- Vérifications (Exercice 3 - Q4 et Q5) ---------- */
SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

SELECT * FROM sys.procedures WHERE name = 'RechercherUneTable';

EXEC dbo.RechercherUneTable @NomTable = N'Tentative';
GO
