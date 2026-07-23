CREATE DATABASE BelleCroissantDB;
GO

USE BelleCroissantDB;
GO

/*=========================================================
TABLA: Metodo de Envio
=========================================================*/
CREATE TABLE DeliveryMethods
(
IdMethod INT IDENTITY(1,1) PRIMARY KEY,
MethodName VARCHAR(30) NOT NULL
);
GO

INSERT INTO DeliveryMethods (MethodName)
VALUES
('Entrega'),
('Recogida')
GO

/*=========================================================
TABLA: Usuarios
=========================================================*/

CREATE TABLE Users
(
    IdUsers INT IDENTITY(1,1) PRIMARY KEY,

    IdMethod INT NOT NULL,

    Firstname NVARCHAR(50) NOT NULL,

    Lastname NVARCHAR(50) NOT NULL,

    Email NVARCHAR(100) NOT NULL UNIQUE,

    cellphone NVARCHAR(20) NOT NULL,

    PasswordHash NVARCHAR(255) NOT NULL,

    UserImage NVARCHAR(255),

    Suscrito BIT NOT NULL DEFAULT 0,    

    CONSTRAINT FK_User_DeliveryMethod
        FOREIGN KEY(IdMethod)
        REFERENCES DeliveryMethods(IdMethod)
);

GO

/*=========================================================
TABLA: Preguntas de Seguridad
=========================================================*/

CREATE TABLE SecurityQuestions
(
    IdQuestion INT IDENTITY(1,1) PRIMARY KEY,

    Question NVARCHAR(200) NOT NULL
);

GO

INSERT INTO SecurityQuestions (Question)
VALUES
('¿Cuál es el apellido de soltera de su madre?'),
('¿Cómo se llamaba su primera mascota?'),
('¿Cuál fue el nombre de su primera escuela?'),
('¿En qué ciudad nació?'),
('¿Cuál es el nombre de su mejor amigo de la infancia?'),
('¿Cuál fue el modelo de su primer automóvil?'),
('¿Cuál es su comida favorita?'),
('¿Cuál es el segundo nombre de su padre?'),
('¿Cuál fue el primer concierto al que asistió?'),
('¿Cuál es el nombre de la calle donde creció?'),
('¿Cuál fue su primer empleo?'),
('¿Cuál es el nombre de su profesor favorito?'),
('¿Cuál es el nombre de su película favorita?'),
('¿Cuál es el nombre de su abuelo materno?'),
('¿Cuál era el apodo que tenía en la infancia?');
GO

/*=========================================================
TABLA: Seguridad
=========================================================*/

CREATE TABLE Security
(
    IdSecurity INT IDENTITY(1,1) PRIMARY KEY,

    IdUser INT NOT NULL,

    IdQuestion INT NOT NULL,

    AnswerHash NVARCHAR(255) NOT NULL,

    CONSTRAINT FK_Security_User
        FOREIGN KEY(IdUser)
        REFERENCES Users(IdUsers),

    CONSTRAINT FK_Security_Question
        FOREIGN KEY(IdQuestion)
        REFERENCES SecurityQuestions(IdQuestion)
);
GO

/*=========================================================
TABLA: Direcciones
=========================================================*/

CREATE TABLE Address
(
    IdAddress INT IDENTITY(1,1) PRIMARY KEY,

    IdUser INT NOT NULL,

    AddressType NVARCHAR(30),

    Street NVARCHAR(150),

    City NVARCHAR(50),

    Country NVARCHAR(50),
    
    PostalCode NVARCHAR(15),

    IsPreferred BIT DEFAULT 0,

    CONSTRAINT FK_Address_User
        FOREIGN KEY(IdUser)
        REFERENCES Users(IdUsers)
);
GO

/*=========================================================
TABLA: Estado del Pedido
=========================================================*/

CREATE TABLE OrderStatus
(
    IdStatus INT IDENTITY(1,1) PRIMARY KEY,

    StatusName NVARCHAR(30) NOT NULL
);
GO

INSERT INTO OrderStatus(StatusName)
VALUES
('Pendiente'),
('Preparando'),
('En camino'),
('Entregado'),
('Cancelado');
GO

/*=========================================================
TABLA: Pedido
=========================================================*/

CREATE TABLE Orders
(
    IdOrder INT IDENTITY(1,1) PRIMARY KEY,

    IdUser INT NOT NULL,

    IdAddress INT NULL,

    OrderDate DATETIME2 NOT NULL DEFAULT(GETDATE()),

    Total DECIMAL(10,2) NOT NULL
        CHECK (Total >= 0),

    IdStatus INT NOT NULL,

    CONSTRAINT FK_Order_User
        FOREIGN KEY(IdUser)
        REFERENCES Users(IdUsers),

    CONSTRAINT FK_Order_Address
        FOREIGN KEY(IdAddress)
        REFERENCES Address(IdAddress),

    CONSTRAINT FK_Order_Status
        FOREIGN KEY(IdStatus)
        REFERENCES OrderStatus(IdStatus)
);
GO
