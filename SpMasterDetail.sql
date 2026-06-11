-- Insert
CREATE or alter PROCEDURE [dbo].[usp_SaveOrder]
    @OrderJson NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @NewOrderId UNIQUEIDENTIFIER = NEWID();
        DECLARE @NewDate DATETIME2 = GETDATE();
        DECLARE @DefaultIsDeleted bit = 0;

        INSERT INTO Orders (Id, CustomerId, OrderCode, OrderDate, ShipName, ShipAddress,ShipCity,ShipCountry, ShipTel, IsDeleted)
        SELECT 
            @NewOrderId, CustomerId, OrderCode, @NewDate, ShipName, ShipAddress,ShipCity,ShipCountry, ShipTel, @DefaultIsDeleted
        FROM OPENJSON(@OrderJson, '$.Order') 
        WITH (
            CustomerId UNIQUEIDENTIFIER,
            OrderCode NVARCHAR(MAX),
            ShipName NVARCHAR(MAX),
            ShipAddress NVARCHAR(MAX),
            ShipCity NVARCHAR(MAX),
            ShipCountry NVARCHAR(MAX),
            ShipTel NVARCHAR(MAX)
        );

        INSERT INTO OrderDetails (Id, OrderId, ProductId, UnitPrice, Quantity, Discount)
        SELECT 
            NEWID(), @NewOrderId, ProductID, UnitPrice, Quantity, Discount
        FROM OPENJSON(@OrderJson, '$.OrderDetail')
        WITH (
            ProductID UNIQUEIDENTIFIER, 
            UnitPrice DECIMAL(18,2),
            Quantity INT,
            Discount DECIMAL(18,2)
        );

        COMMIT TRANSACTION;
        PRINT 'ذخیره با موفقیت انجام شد';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
       
        PRINT 'خطا رخ داد: ' + ERROR_MESSAGE(); 
    END CATCH
END
GO
DECLARE @json NVARCHAR(MAX) = N'{
  "Order": {
    "CustomerId": "6a57e401-4d4d-47b1-0019-08dec0b615b6",
    "OrderCode": "ORD-1001",
    "ShipName": "Test Name",
    "ShipAddress": "Test Address",
    "ShipCity": "Tehran",
    "ShipCountry": "Iran",
    "ShipTel": "02112345678"
  },
  "OrderDetail": [
    {
      "ProductID": "2d9b0456-6c92-48d0-ab0f-a7f5314caa29",
      "UnitPrice": 45000000.00,
      "Quantity": 10,
      "Discount": 0.00
    },
    {
      "ProductID": "c189f370-7d6f-4f4a-87ae-6b262b517963",
      "UnitPrice": 12500000.00,
      "Quantity": 5,
      "Discount": 500000.00
    }
  ]
}';

-- حالا اجرای پروژر برای تست
EXEC dbo.usp_SaveOrder @OrderJson = @json;

GO

SELECT * FROM Orders;
GO
SELECT * FROM OrderDetails;
GO
SELECT * FROM Products;
GO








--UPDATE
CREATE OR ALTER PROCEDURE [dbo].[usp_UpdateOrder]
    @OrderJson NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. استخراج اطلاعات اصلی سفارش از جیسون
        DECLARE @OrderId UNIQUEIDENTIFIER;
        
        SELECT @OrderId = Id 
        FROM OPENJSON(@OrderJson, '$.Order') 
        WITH (Id UNIQUEIDENTIFIER);

        IF @OrderId IS NULL
        BEGIN
            RAISERROR('OrderId جهت آپدیت یافت نشد.', 16, 1);
        END

        -- 2. بروزرسانی جدول اصلی (Orders)
        UPDATE O
        SET 
            O.CustomerId = J.CustomerId,
            O.OrderCode = J.OrderCode,
            O.ShipName = J.ShipName,
            O.ShipAddress = J.ShipAddress,
            O.ShipCity = J.ShipCity,
            O.ShipCountry = J.ShipCountry,
            O.ShipTel = J.ShipTel
            -- فیلد تاریخ معمولا در آپدیت تغییر نمی‌کند مگر نیاز باشد
        FROM Orders O
        INNER JOIN OPENJSON(@OrderJson, '$.Order')
        WITH (
            CustomerId UNIQUEIDENTIFIER,
            OrderCode NVARCHAR(MAX),
            ShipName NVARCHAR(MAX),
            ShipAddress NVARCHAR(MAX),
            ShipCity NVARCHAR(MAX),
            ShipCountry NVARCHAR(MAX),
            ShipTel NVARCHAR(MAX)
        ) J ON O.Id = @OrderId;

        -- 3. حذف جزئیات قبلی (OrderDetails)
        DELETE FROM OrderDetails WHERE OrderId = @OrderId;

        -- 4. درج جزئیات جدید
        INSERT INTO OrderDetails (Id, OrderId, ProductId, UnitPrice, Quantity, Discount)
        SELECT 
            NEWID(), @OrderId, ProductID, UnitPrice, Quantity, Discount
        FROM OPENJSON(@OrderJson, '$.OrderDetail')
        WITH (
            ProductID UNIQUEIDENTIFIER, 
            UnitPrice DECIMAL(18,2),
            Quantity INT,
            Discount DECIMAL(18,2)
        );

        COMMIT TRANSACTION;
        SELECT 'Order Updated Successfully' AS Result;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END
GO
DECLARE @json NVARCHAR(MAX) = N'{
  "Order": {
    "Id": "0B72D8FD-3DA0-4A12-88DF-ED9B86175395",
    "CustomerId": "6a57e401-4d4d-47b1-0019-08dec0b615b6",
    "OrderCode": "ORD-1001",
    "ShipName": "Test UpdateName",
    "ShipAddress": "Test Address",
    "ShipCity": "Tehran",
    "ShipCountry": "Iran",
    "ShipTel": "02112345678"
  },
  "OrderDetail": [
    {
      "ProductID": "2d9b0456-6c92-48d0-ab0f-a7f5314caa29",
      "UnitPrice": 45000000.00,
      "Quantity": 10,
      "Discount": 0.00
    }
  ]
}';

-- حالا اجرای پروژر برای تست
EXEC dbo.usp_UpdateOrder @OrderJson = @json;

GO





--DELETE
CREATE OR ALTER PROCEDURE [dbo].[usp_DeleteOrder]
    @OrderId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- ۱. ابتدا حذف از جدول جزئیات
        UPDATE O
        SET 
            o.IsDeleted = 1

        FROM Orders O
        WHERE Id = @OrderId;


        COMMIT TRANSACTION;
        SELECT 'Order Deleted Successfully' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END
GO
EXEC dbo.usp_DeleteOrder @OrderId = '0B72D8FD-3DA0-4A12-88DF-ED9B86175395';


