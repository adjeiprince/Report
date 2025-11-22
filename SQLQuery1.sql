CREATE TABLE [dbo].[Admin] (
    [Id]       INT           NOT NULL,
    [Name] VARCHAR (100) NOT NULL,
    [Username] VARCHAR (100) NOT NULL,
    [Password] VARCHAR (100) NOT NULL,
    [ConfPass] VARCHAR (100) NOT NULL,
    [Role]     VARCHAR (100) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

