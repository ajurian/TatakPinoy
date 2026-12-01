-- Tatak Pinoy schema (SRS Section 9). The only schema definition: the generated
-- create-and-seed.sql embeds this file, and the test fixture runs it against TatakPinoy_Test.
-- No CREATE DATABASE or USE here, so it can be applied to any empty database (ADR-0005).
-- Every listed-value CHECK holds the SRS text exactly; C# enum names match it (ADR-0003).

-- sqlcmd starts with QUOTED_IDENTIFIER OFF; the unique index on the computed ProductCode needs it ON.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE TABLE Users (
    UserId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    FullName      NVARCHAR(100)  NOT NULL,
    Email         NVARCHAR(254)  NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
    PasswordHash  VARBINARY(32)  NOT NULL,
    Salt          VARBINARY(16)  NOT NULL,
    Phone         NVARCHAR(20)   NOT NULL,
    Role          NVARCHAR(10)   NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN (N'Buyer', N'Seller', N'Admin')),
    CreatedAt     DATETIME2      NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSDATETIME()
);
GO

CREATE TABLE Brands (
    BrandId           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Brands PRIMARY KEY,
    SellerUserId      INT            NOT NULL CONSTRAINT FK_Brands_Users REFERENCES Users (UserId)
                                              CONSTRAINT UQ_Brands_SellerUserId UNIQUE,
    BrandName         NVARCHAR(100)  NOT NULL,
    OwnerName         NVARCHAR(100)  NOT NULL,
    Province          NVARCHAR(50)   NOT NULL,
    Region            NVARCHAR(10)   NOT NULL,
    Story             NVARCHAR(2000) NOT NULL,
    LogoPath          NVARCHAR(260)  NULL,
    DtiBnNo           NVARCHAR(30)   NOT NULL,
    BirCorNo          NVARCHAR(30)   NOT NULL,
    ProofImagePath    NVARCHAR(260)  NOT NULL,
    OwnerIdImagePath  NVARCHAR(260)  NOT NULL,
    Status            NVARCHAR(10)   NOT NULL CONSTRAINT CK_Brands_Status CHECK (Status IN (N'Pending', N'Approved', N'Rejected', N'Suspended')),
    StatusReason      NVARCHAR(500)  NULL,
    SubmittedAt       DATETIME2      NOT NULL,
    ReviewedAt        DATETIME2      NULL
);
GO

CREATE TABLE Products (
    ProductId    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    BrandId      INT            NOT NULL CONSTRAINT FK_Products_Brands REFERENCES Brands (BrandId),
    ProductCode  AS ('TP-' + RIGHT('000000' + CAST(ProductId AS VARCHAR(10)), 6)) PERSISTED
                                CONSTRAINT UQ_Products_ProductCode UNIQUE,
    Name         NVARCHAR(100)  NOT NULL,
    Category     NVARCHAR(30)   NOT NULL,
    Price        DECIMAL(10,2)  NOT NULL CONSTRAINT CK_Products_Price CHECK (Price > 0),
    Stock        INT            NOT NULL CONSTRAINT CK_Products_Stock CHECK (Stock >= 0),
    Description  NVARCHAR(2000) NOT NULL,
    ImagePath    NVARCHAR(260)  NOT NULL,
    Materials    NVARCHAR(200)  NOT NULL,
    OriginTag    NVARCHAR(20)   NOT NULL CONSTRAINT CK_Products_OriginTag CHECK (OriginTag IN (N'PH-Made', N'PH-Designed', N'Disclosed Import')),
    MadeIn       NVARCHAR(60)   NOT NULL,
    IsHidden     BIT            NOT NULL CONSTRAINT DF_Products_IsHidden DEFAULT 0,
    IsSuspended  BIT            NOT NULL CONSTRAINT DF_Products_IsSuspended DEFAULT 0,
    CreatedAt    DATETIME2      NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT SYSDATETIME()
);
GO

CREATE TABLE CartItems (
    CartItemId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CartItems PRIMARY KEY,
    BuyerUserId  INT NOT NULL CONSTRAINT FK_CartItems_Users REFERENCES Users (UserId),
    ProductId    INT NOT NULL CONSTRAINT FK_CartItems_Products REFERENCES Products (ProductId),
    Quantity     INT NOT NULL CONSTRAINT CK_CartItems_Quantity CHECK (Quantity >= 1)
);
GO

-- One cart line per product per Buyer. It also keeps the range locks of Add and Checkout to one Buyer's keys.
CREATE UNIQUE INDEX UQ_CartItems_Buyer_Product ON CartItems (BuyerUserId, ProductId);
GO

CREATE TABLE Orders (
    OrderId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    BuyerUserId    INT            NOT NULL CONSTRAINT FK_Orders_Users REFERENCES Users (UserId),
    BrandId        INT            NOT NULL CONSTRAINT FK_Orders_Brands REFERENCES Brands (BrandId),
    ShipAddress    NVARCHAR(200)  NOT NULL,
    ShipProvince   NVARCHAR(50)   NOT NULL,
    PaymentMethod  NVARCHAR(10)   NOT NULL CONSTRAINT CK_Orders_PaymentMethod CHECK (PaymentMethod IN (N'COD', N'GCash', N'Card')),
    PaymentStatus  NVARCHAR(10)   NOT NULL CONSTRAINT CK_Orders_PaymentStatus CHECK (PaymentStatus IN (N'Unpaid', N'Paid')),
    Status         NVARCHAR(10)   NOT NULL CONSTRAINT CK_Orders_Status CHECK (Status IN (N'Placed', N'Packed', N'Shipped', N'Delivered', N'Completed', N'Cancelled')),
    Subtotal       DECIMAL(10,2)  NOT NULL,
    ShippingFee    DECIMAL(10,2)  NOT NULL,
    PlatformFee    DECIMAL(10,2)  NOT NULL,
    Total          DECIMAL(10,2)  NOT NULL,
    PlacedAt       DATETIME2      NOT NULL
);
GO

CREATE TABLE OrderItems (
    OrderItemId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
    OrderId      INT           NOT NULL CONSTRAINT FK_OrderItems_Orders REFERENCES Orders (OrderId),
    ProductId    INT           NOT NULL CONSTRAINT FK_OrderItems_Products REFERENCES Products (ProductId),
    Quantity     INT           NOT NULL CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity >= 1),
    UnitPrice    DECIMAL(10,2) NOT NULL
);
GO

CREATE TABLE OrderStatusHistory (
    HistoryId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderStatusHistory PRIMARY KEY,
    OrderId    INT           NOT NULL CONSTRAINT FK_OrderStatusHistory_Orders REFERENCES Orders (OrderId),
    Status     NVARCHAR(10)  NOT NULL CONSTRAINT CK_OrderStatusHistory_Status CHECK (Status IN (N'Placed', N'Packed', N'Shipped', N'Delivered', N'Completed', N'Cancelled')),
    ChangedAt  DATETIME2     NOT NULL
);
GO

CREATE TABLE Reviews (
    ReviewId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Reviews PRIMARY KEY,
    OrderItemId     INT            NOT NULL CONSTRAINT FK_Reviews_OrderItems REFERENCES OrderItems (OrderItemId)
                                            CONSTRAINT UQ_Reviews_OrderItemId UNIQUE,
    ProductId       INT            NOT NULL CONSTRAINT FK_Reviews_Products REFERENCES Products (ProductId),
    BuyerUserId     INT            NOT NULL CONSTRAINT FK_Reviews_Users REFERENCES Users (UserId),
    ProductRating   INT            NOT NULL CONSTRAINT CK_Reviews_ProductRating CHECK (ProductRating BETWEEN 1 AND 5),
    DeliveryRating  INT            NOT NULL CONSTRAINT CK_Reviews_DeliveryRating CHECK (DeliveryRating BETWEEN 1 AND 5),
    Text            NVARCHAR(2000) NOT NULL,
    SellerReply     NVARCHAR(1000) NULL,
    ReplyAt         DATETIME2      NULL,
    CreatedAt       DATETIME2      NOT NULL
);
GO

CREATE TABLE Reports (
    ReportId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Reports PRIMARY KEY,
    ReporterUserId  INT            NOT NULL CONSTRAINT FK_Reports_Users REFERENCES Users (UserId),
    BrandId         INT            NOT NULL CONSTRAINT FK_Reports_Brands REFERENCES Brands (BrandId),
    ProductId       INT            NULL     CONSTRAINT FK_Reports_Products REFERENCES Products (ProductId),
    Note            NVARCHAR(1000) NOT NULL,
    Status          NVARCHAR(10)   NOT NULL CONSTRAINT CK_Reports_Status CHECK (Status IN (N'Open', N'Dismissed', N'Actioned')),
    AdminAction     NVARCHAR(20)   NULL     CONSTRAINT CK_Reports_AdminAction CHECK (AdminAction IN (N'SuspendProduct', N'SuspendBrand')),
    CreatedAt       DATETIME2      NOT NULL,
    ResolvedAt      DATETIME2      NULL
);
GO
