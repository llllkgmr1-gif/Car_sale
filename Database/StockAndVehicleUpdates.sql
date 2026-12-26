-- Run in the CarSale database.
CREATE OR ALTER PROCEDURE production.Stock_UpdateStock
    @quantity int,
    @vehicle_id int,
    @store_id int
AS
BEGIN
    SET NOCOUNT ON;
    IF @quantity <= 0
        THROW 50001, 'Quantity must be positive.', 1;

    UPDATE st
    SET st.quantity = st.quantity - @quantity
    FROM production.stocks AS st
    INNER JOIN production.vehicles AS v
        ON st.product_id = v.product_id AND st.store_id = v.store_id
    WHERE v.vehicle_id = @vehicle_id
      AND st.store_id = @store_id
      AND st.quantity >= @quantity;

    IF @@ROWCOUNT = 0
        THROW 50002, 'Matching stock was not found or quantity is insufficient.', 1;
END;
GO

CREATE OR ALTER PROCEDURE production.Vehicle_UpdateStatus
    @vehicle_id int,
    @store_id int
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE production.vehicles
    SET vehicle_status = 'Sold'
    WHERE vehicle_id = @vehicle_id
      AND store_id = @store_id
      AND vehicle_status = 'Available';

    IF @@ROWCOUNT = 0
        THROW 50003, 'Vehicle is unavailable or belongs to another store.', 1;
END;
GO
