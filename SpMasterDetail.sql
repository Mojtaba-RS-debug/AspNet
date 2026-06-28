-- Insert
CREATE or alter PROCEDURE [dbo].[usp_SaveOrder]
    @OrderJson NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @ActualOrderId UNIQUEIDENTIFIER;
        DECLARE @InsertedOrderId TABLE (OrderId UNIQUEIDENTIFIER);
        DECLARE @DefaultIsDeleted bit = 0;

        INSERT INTO OrderHeader(Id, CustomerId, Seller, Buyer,IsDeleted)
        OUTPUT INSERTED.Id INTO @InsertedOrderId
        SELECT 
            NEWID(), CustomerId, Seller, Buyer,@DefaultIsDeleted
        FROM OPENJSON(@OrderJson, '$.OrderHeader') 
        WITH (
            CustomerId UNIQUEIDENTIFIER,
            Seller NVARCHAR(MAX),
            Buyer NVARCHAR(MAX)
        );

        SELECT TOP 1 @ActualOrderId = OrderId FROM @InsertedOrderId;

        INSERT INTO OrderDetail (Id, OrderHeaderId, ProductId, UnitPrice, Quantity, Discount)
        SELECT 
            NEWID(), @ActualOrderId, ProductID, UnitPrice, Quantity, Discount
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
  "OrderHeader": {
    "CustomerId": "570014ca-ce46-4328-09e3-08ded421cb9d",
    "Seller": "M",
    "Buyer": "A"
  },
  "OrderDetail": [
    {
      "ProductID": "c2293a98-368b-4900-8463-9bd37378a997",
      "UnitPrice": 3200000.00,
      "Quantity": 5,
      "Discount": 10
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

        DECLARE @OrderHeaderId UNIQUEIDENTIFIER;
        
        SELECT @OrderHeaderId = Id 
        FROM OPENJSON(@OrderJson, '$.OrderHeader') 
        WITH (Id UNIQUEIDENTIFIER);

        IF @OrderHeaderId IS NULL
        BEGIN
            RAISERROR('OrderId جهت آپدیت یافت نشد.', 16, 1);
        END

        UPDATE O
        SET 
            O.CustomerId = J.CustomerId,
            O.Seller = J.Seller,
            O.Buyer = J.Buyer

        FROM OrderHeader O
        INNER JOIN OPENJSON(@OrderJson, '$.OrderHeader')
        WITH (
            CustomerId UNIQUEIDENTIFIER,
            Seller NVARCHAR(MAX),
            Buyer NVARCHAR(MAX)
        ) J ON O.Id = @OrderHeaderId;

        -- 3. حذف جزئیات قبلی (OrderDetails)
        DELETE FROM OrderDetail WHERE OrderHeaderId = @OrderHeaderId;

        -- 4. درج جزئیات جدید
        INSERT INTO OrderDetail (Id, OrderHeaderId, ProductId, UnitPrice, Quantity, Discount)
        SELECT 
            NEWID(), @OrderHeaderId, ProductID, UnitPrice, Quantity, Discount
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
  "OrderHeader": {
    "Id": "6741f456-991d-4551-9c1b-23d15fc904a3",
    "CustomerId": "570014ca-ce46-4328-09e3-08ded421cb9d",
    "Seller": "Test",
    "Buyer": "Test"
  },
  "OrderDetail": [
    {
      "ProductID": "8dbf4e69-de82-4e8c-a2e2-c9f41cc2a6b7",
      "UnitPrice": 8500000.00,
      "Quantity": 10,
      "Discount": 0
    }
  ]
}';

-- حالا اجرای پروژر برای تست
EXEC dbo.usp_UpdateOrder @OrderJson = @json;

GO





--DELETE
CREATE OR ALTER PROCEDURE [dbo].[usp_DeleteOrder]
    @OrderHeaderId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- ۱. ابتدا حذف از جدول جزئیات
        UPDATE O
        SET 
            o.IsDeleted = 1

        FROM OrderHeader O
        WHERE Id = @OrderHeaderId;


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
EXEC dbo.usp_DeleteOrder @OrderHeaderId = '0B72D8FD-3DA0-4A12-88DF-ED9B86175395';


