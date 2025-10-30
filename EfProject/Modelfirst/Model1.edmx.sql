
-- --------------------------------------------------
-- Entity Designer DDL Script for SQL Server 2005, 2008, 2012 and Azure
-- --------------------------------------------------
-- Date Created: 10/09/2025 16:59:12
-- Generated from EDMX file: C:\Users\kapil.x1\source\repos\EfProject\Modelfirst\Model1.edmx
-- --------------------------------------------------

SET QUOTED_IDENTIFIER OFF;
GO
USE [pizzadb];
GO
IF SCHEMA_ID(N'dbo') IS NULL EXECUTE(N'CREATE SCHEMA [dbo]');
GO

-- --------------------------------------------------
-- Dropping existing FOREIGN KEY constraints
-- --------------------------------------------------


-- --------------------------------------------------
-- Dropping existing tables
-- --------------------------------------------------


-- --------------------------------------------------
-- Creating all tables
-- --------------------------------------------------

-- Creating table 'pizzas'
CREATE TABLE [dbo].[pizzas] (
    [Pid] int IDENTITY(1,1) NOT NULL,
    [pizzaname] varchar(20)  NOT NULL,
    [Description] nvarchar(20)  NOT NULL,
    [price] int  NOT NULL,
    [Type] char(20)  NOT NULL
);
GO

-- --------------------------------------------------
-- Creating all PRIMARY KEY constraints
-- --------------------------------------------------

-- Creating primary key on [Pid] in table 'pizzas'
ALTER TABLE [dbo].[pizzas]
ADD CONSTRAINT [PK_pizzas]
    PRIMARY KEY CLUSTERED ([Pid] ASC);
GO

-- --------------------------------------------------
-- Creating all FOREIGN KEY constraints
-- --------------------------------------------------

-- --------------------------------------------------
-- Script has ended
-- --------------------------------------------------