UPDATE Products
SET Discount = 
    CASE 
        WHEN Discount > 100 THEN 100
        WHEN Discount < 0 THEN 0
        ELSE Discount
    END
GO
UPDATE Products
SET Discount = CAST(Discount AS INT);
GO
SELECT * FROM Products
GO
GO


UPDATE OrderDetails
SET Discount = 
    CASE 
        WHEN Discount > 100 THEN 100
        WHEN Discount < 0 THEN 0
        ELSE Discount
    END
GO
UPDATE OrderDetails
SET Discount = CAST(Discount AS INT);
GO
SELECT * FROM OrderDetails