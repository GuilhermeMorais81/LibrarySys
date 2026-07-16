/* 
CREATE TABLE [Author] 
    (
     [AuthorId] UNIQUEIDENTIFIER NOT NULL , 
     [Name] NVARCHAR (160) NOT NULL , 
     [Country] NVARCHAR (160) NOT NULL,
     [MagnumOpus] NVARCHAR (160) NOT NULL
    )
GO

ALTER TABLE [Author] ADD CONSTRAINT [Author_PK] PRIMARY KEY CLUSTERED ([AuthorId])
     WITH (
     ALLOW_PAGE_LOCKS = ON , 
     ALLOW_ROW_LOCKS = ON )
GO

CREATE TABLE [Book] 
    (
     [AuthorId] UNIQUEIDENTIFIER NOT NULL , 
     [BookId] UNIQUEIDENTIFIER NOT NULL , 
     [Title] NVARCHAR (160) NOT NULL , 
     [ReleaseYear] SMALLINT NOT NULL , 
     [Price] DECIMAL (6,2) NOT NULL 
    )
GO 

ALTER TABLE [Book]
ADD CONSTRAINT [UQ_AUTHOR_BOOK] UNIQUE([AuthorId], [Title])


CREATE NONCLUSTERED INDEX [Book__IDX] ON [Book] 
    ( 
     [AuthorId] 
    ) 
GO

ALTER TABLE [Book] ADD CONSTRAINT [Book_PK] PRIMARY KEY CLUSTERED ([BookId])
     WITH (
     ALLOW_PAGE_LOCKS = ON , 
     ALLOW_ROW_LOCKS = ON )
GO

CREATE TABLE [BookInventory] 
    (
     [BookInventoryId] UNIQUEIDENTIFIER NOT NULL , 
     [Quantity] SMALLINT , 
     [BookId] UNIQUEIDENTIFIER NOT NULL 
    )
GO

ALTER TABLE [BookInventory] ADD CONSTRAINT [BookInventory_PK] PRIMARY KEY CLUSTERED ([BookInventoryId])
     WITH (
     ALLOW_PAGE_LOCKS = ON , 
     ALLOW_ROW_LOCKS = ON )
GO


ALTER TABLE [BookInventory] ADD CONSTRAINT [BookInventory_Book_UN] UNIQUE NONCLUSTERED ([BookId])
GO

CREATE TABLE [Order] 
    (
     [UserId] UNIQUEIDENTIFIER NOT NULL , 
     [OrderId] UNIQUEIDENTIFIER NOT NULL , 
     [TotalValue] DECIMAL (8,2) NOT NULL 
    )
GO

ALTER TABLE [Order] ADD CONSTRAINT [Order_PK] PRIMARY KEY CLUSTERED ([OrderId])
     WITH (
     ALLOW_PAGE_LOCKS = ON , 
     ALLOW_ROW_LOCKS = ON )
GO

CREATE TABLE [OrderItem] 
    (
     [OrderId] UNIQUEIDENTIFIER NOT NULL , 
     [BookId] UNIQUEIDENTIFIER NOT NULL , 
     [OrderItemId] UNIQUEIDENTIFIER NOT NULL , 
     [Quantity] TINYINT NOT NULL 
    )
GO

ALTER TABLE [OrderItem] ADD CONSTRAINT [OrderItem_PK] PRIMARY KEY CLUSTERED ([OrderItemId])
     WITH (
     ALLOW_PAGE_LOCKS = ON , 
     ALLOW_ROW_LOCKS = ON )
GO

CREATE TABLE [User] 
    (
     [UserId] UNIQUEIDENTIFIER NOT NULL , 
     [Name] NVARCHAR (160) NOT NULL , 
     [PasswordHash] VARCHAR (60) NOT NULL , 
     [Email] VARCHAR (160) NOT NULL 
    )
GO

ALTER TABLE [User] ADD CONSTRAINT [User_PK] PRIMARY KEY CLUSTERED ([UserId])
     WITH (
     ALLOW_PAGE_LOCKS = ON , 
     ALLOW_ROW_LOCKS = ON )
GO

ALTER TABLE [User] ADD CONSTRAINT [User__UN] UNIQUE NONCLUSTERED ([Email])
GO

ALTER TABLE [Book] 
    ADD CONSTRAINT [Book_Author_FK] FOREIGN KEY 
    ( 
     [Author_AuthorId]
    ) 
    REFERENCES [Author] 
    ( 
     [AuthorId] 
    ) 
    ON DELETE NO ACTION 
    ON UPDATE NO ACTION 
GO

ALTER TABLE [BookInventory] 
    ADD CONSTRAINT [BookInventory_Book_FK] FOREIGN KEY 
    ( 
     [BookId]
    ) 
    REFERENCES [Book] 
    ( 
     [BookId] 
    ) 
    ON DELETE NO ACTION 
    ON UPDATE NO ACTION 
GO

ALTER TABLE [Order] 
    ADD CONSTRAINT [Order_User_FK] FOREIGN KEY 
    ( 
     [UserId]
    ) 
    REFERENCES [User] 
    ( 
     [UserId] 
    ) 
    ON DELETE NO ACTION 
    ON UPDATE NO ACTION 
GO

ALTER TABLE [OrderItem] 
    ADD CONSTRAINT [OrderItem_Book_FK] FOREIGN KEY 
    ( 
     [BookId]
    ) 
    REFERENCES [Book] 
    ( 
     [BookId] 
    ) 
    ON DELETE NO ACTION 
    ON UPDATE NO ACTION 
GO

ALTER TABLE [OrderItem] 
    ADD CONSTRAINT [OrderItem_Order_FK] FOREIGN KEY 
    ( 
     [OrderId]
    ) 
    REFERENCES [Order] 
    ( 
     [OrderId] 
    ) 
    ON DELETE NO ACTION 
    ON UPDATE NO ACTION 
GO

ALTER TABLE [Book]
ADD CONSTRAINT [CK_RELEASE_YEAR] CHECK(([ReleaseYear] >= 1450) AND ([ReleaseYear] <= GETDATE()))

ALTER TABLE [BookInventory]
ADD CONSTRAINT [CK_QUANTITY] CHECK([Quantity] >= 0)

ALTER TABLE [Order]
ADD CONSTRAINT [CK_TOTAL_VALUE] CHECK([TotalValue] >= 0)

ALTER TABLE [OrderItem]
ADD CONSTRAINT [CK_QUANTITY_ORDER_ITEM] CHECK([Quantity] >= 0) 

ALTER TABLE [Author]
ADD CONSTRAINT [UQ_MagnumOpus] UNIQUE([MagnumOpus])

CREATE OR ALTER PROCEDURE [PROC_ChangeBookQuantity] 
    @Increase SMALLINT, @BookId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [BookInventory]
    SET [Quantity] = [Quantity] + @Increase
    WHERE [BookId] = @BookId
END;
GO

CREATE OR ALTER VIEW [VW_ORDER_SHORT] AS
SELECT 
    [User].[Name] AS [UserName],
    [User].[Email] AS [UserMail],
    [Order].[TotalValue] AS [OrderTotalVl],
    COUNT([OrderItem].[OrderItemId]) AS [NumItems]
FROM
    [Order]
    INNER JOIN [User] ON [Order].[UserId] = [User].[UserId]
    INNER JOIN [OrderItem] ON [Order].[OrderId] = [OrderItem].[OrderId]
GROUP BY 
    [User].[Name],
    [User].[Email],
    [Order].[TotalValue]

CREATE OR ALTER VIEW [VW_ORDER_VERBOSE] AS
SELECT
    [Order].[OrderId],
    [User].[Name] AS [UserName],
    [User].[Email] AS [UserMail],
    [Order].[TotalValue] AS [OrderTotalVl],
    [Book].[Title] AS [Book],
    [OrderItem].[Quantity]
FROM
    [Order]
    INNER JOIN [User] ON [Order].[UserId] = [User].[UserId]
    INNER JOIN [OrderItem] ON [Order].[OrderId] = [OrderItem].[OrderId]
    INNER JOIN [Book] ON [OrderItem].[BookId] = [Book].[BookId]
*/
