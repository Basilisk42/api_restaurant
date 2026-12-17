

USE NhaHang;
GO

-- 1. BANG TABLES: QUAN LY BAN
CREATE TABLE tables (
    TableID INT IDENTITY(1,1) PRIMARY KEY,
    TableName NVARCHAR(50) NOT NULL,
    Area NVARCHAR(100) NOT NULL,
    Capacity INT NOT NULL DEFAULT 4,
    TableStatus VARCHAR(20) NOT NULL DEFAULT 'Available',
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT CK_tables_Capacity
        CHECK (Capacity > 0),

    CONSTRAINT CK_tables_Status
        CHECK (TableStatus IN
        ('Available', 'Occupied', 'Reserved', 'Cleaning'))
);
GO

-- 2. BANG MENU_ITEMS: DANH SACH MON
CREATE TABLE menu_items (
    ItemID INT IDENTITY(1,1) PRIMARY KEY,
    ItemName NVARCHAR(150) NOT NULL,
    Description NVARCHAR(500),
    Category NVARCHAR(100) NOT NULL,
    Price DECIMAL(12,2) NOT NULL,
    ImageURL NVARCHAR(500),
    Station VARCHAR(20) NOT NULL DEFAULT 'Kitchen',
    IsAvailable BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT CK_menu_items_Price
        CHECK (Price >= 0),

    CONSTRAINT CK_menu_items_Station
        CHECK (Station IN ('Kitchen', 'Bar', 'Both'))
);
GO

-- 3. BANG MODIFIERS: TUY CHON MON
CREATE TABLE modifiers (
    ModifierID INT IDENTITY(1,1) PRIMARY KEY,
    ItemID INT NOT NULL,
    ModifierName NVARCHAR(100) NOT NULL,
    ModifierType NVARCHAR(50),
    ExtraPrice DECIMAL(12,2) NOT NULL DEFAULT 0,
    IsAvailable BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_modifiers_menu_items
        FOREIGN KEY (ItemID) REFERENCES menu_items(ItemID),

    CONSTRAINT CK_modifiers_ExtraPrice
        CHECK (ExtraPrice >= 0)
);
GO

-- 4. BANG ORDERS: DON GOI MON
CREATE TABLE orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    OrderCode VARCHAR(30) NOT NULL UNIQUE,
    TableID INT NULL,
    OrderType VARCHAR(20) NOT NULL,
    OrderStatus VARCHAR(20) NOT NULL DEFAULT 'Pending',
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    Note NVARCHAR(500),

    CONSTRAINT FK_orders_tables
        FOREIGN KEY (TableID) REFERENCES tables(TableID),

    CONSTRAINT CK_orders_OrderType
        CHECK (OrderType IN ('DineIn', 'Takeaway')),

    CONSTRAINT CK_orders_OrderStatus
        CHECK (OrderStatus IN
        ('Pending', 'Preparing', 'Completed', 'Cancelled', 'Paid')),

    CONSTRAINT CK_orders_Table
        CHECK (
            (OrderType = 'DineIn' AND TableID IS NOT NULL)
            OR
            (OrderType = 'Takeaway' AND TableID IS NULL)
        )
);
GO

-- 5. BANG ORDER_ITEMS: CHI TIET DON HANG
CREATE TABLE order_items (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    ItemID INT NOT NULL,
    ItemName NVARCHAR(150) NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(12,2) NOT NULL,
    Note NVARCHAR(500),
    ItemStatus VARCHAR(20) NOT NULL DEFAULT 'Pending',
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_order_items_orders
        FOREIGN KEY (OrderID) REFERENCES orders(OrderID),

    CONSTRAINT FK_order_items_menu_items
        FOREIGN KEY (ItemID) REFERENCES menu_items(ItemID),

    CONSTRAINT CK_order_items_Quantity
        CHECK (Quantity > 0),

    CONSTRAINT CK_order_items_UnitPrice
        CHECK (UnitPrice >= 0),

    CONSTRAINT CK_order_items_Status
        CHECK (ItemStatus IN
        ('Pending', 'Preparing', 'Completed', 'Cancelled'))
);
GO

-- 6. BANG KITCHEN_TICKETS: PHIEU CHE BIEN
CREATE TABLE kitchen_tickets (
    TicketID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    Station VARCHAR(20) NOT NULL,
    TicketStatus VARCHAR(20) NOT NULL DEFAULT 'Pending',
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    StartedAt DATETIME2 NULL,
    CompletedAt DATETIME2 NULL,

    CONSTRAINT FK_kitchen_tickets_orders
        FOREIGN KEY (OrderID) REFERENCES orders(OrderID),

    CONSTRAINT CK_kitchen_tickets_Station
        CHECK (Station IN ('Kitchen', 'Bar')),

    CONSTRAINT CK_kitchen_tickets_Status
        CHECK (TicketStatus IN
        ('Pending', 'Preparing', 'Completed', 'Cancelled'))
);
GO

-- 7. BANG STOCK_ISSUES: PHIEU XUAT KHO
CREATE TABLE stock_issues (
    IssueID INT IDENTITY(1,1) PRIMARY KEY,
    IssueCode VARCHAR(30) NOT NULL UNIQUE,
    OrderID INT NULL,
    IssueDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    Reason NVARCHAR(300) NOT NULL,
    IssueStatus VARCHAR(20) NOT NULL DEFAULT 'Draft',
    Note NVARCHAR(500),

    CONSTRAINT FK_stock_issues_orders
        FOREIGN KEY (OrderID) REFERENCES orders(OrderID),

    CONSTRAINT CK_stock_issues_Status
        CHECK (IssueStatus IN ('Draft', 'Confirmed', 'Cancelled'))
);
GO

-- 8. BANG INVOICES: HOA DON
CREATE TABLE invoices (
    InvoiceID INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceCode VARCHAR(30) NOT NULL UNIQUE,
    OrderID INT NOT NULL,
    SubTotal DECIMAL(12,2) NOT NULL DEFAULT 0,
    DiscountAmount DECIMAL(12,2) NOT NULL DEFAULT 0,
    TotalAmount DECIMAL(12,2) NOT NULL DEFAULT 0,
    PaymentMethod VARCHAR(20),
    InvoiceStatus VARCHAR(20) NOT NULL DEFAULT 'Unpaid',
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    PaidAt DATETIME2 NULL,

    CONSTRAINT FK_invoices_orders
        FOREIGN KEY (OrderID) REFERENCES orders(OrderID),

    CONSTRAINT CK_invoices_Amounts
        CHECK (
            SubTotal >= 0
            AND DiscountAmount >= 0
            AND DiscountAmount <= SubTotal
            AND TotalAmount >= 0
        ),

    CONSTRAINT CK_invoices_PaymentMethod
        CHECK (
            PaymentMethod IS NULL
            OR PaymentMethod IN ('Cash', 'BankTransfer', 'Card')
        ),

    CONSTRAINT CK_invoices_Status
        CHECK (InvoiceStatus IN ('Unpaid', 'Paid', 'Cancelled'))
);
GO

-- CAC CHI MUC HO TRO TRUY VAN
CREATE INDEX IX_orders_TableID
ON orders(TableID);

CREATE INDEX IX_orders_CreatedAt
ON orders(CreatedAt);

CREATE INDEX IX_order_items_OrderID
ON order_items(OrderID);

CREATE INDEX IX_kitchen_tickets_OrderID
ON kitchen_tickets(OrderID);

CREATE INDEX IX_stock_issues_OrderID
ON stock_issues(OrderID);

CREATE INDEX IX_invoices_OrderID
ON invoices(OrderID);
GO
