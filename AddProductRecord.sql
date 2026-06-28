INSERT INTO [dbo].[Product] 
(Id, Code, Title, UnitPrice, Quantity, Discount, RecordDescription, IsDeleted)
VALUES
(
    NEWID(),
    'PRD-001',
    'ASUS Zenbook 14 Laptop',
    25000000.00,
    15,
    5,
    'Ultra-slim laptop with Intel 12th Gen processor, 16GB RAM, 512GB SSD',
    0
),
(
    NEWID(),
    'PRD-002',
    'Sony WH-1000XM5 Wireless Headphones',
    8500000.00,
    30,
    0,
    'Active noise canceling headphones with exceptional sound quality and 30hr battery life',
    0
),
(
    NEWID(),
    'PRD-003',
    'Razer BlackWidow V3 Mechanical Keyboard',
    3200000.00,
    8,
    10,
    'Gaming keyboard with green switches and RGB Chroma lighting',
    0
);