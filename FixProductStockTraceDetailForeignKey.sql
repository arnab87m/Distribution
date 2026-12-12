USE [rksinha1_sinhamarketing];
GO

SET XACT_ABORT ON;

IF EXISTS
(
    SELECT 1
    FROM dbo.ProductStockTraceDetail AS detail
    LEFT JOIN dbo.ProductStockTrace AS trace
        ON trace.Id = detail.TraceId
    WHERE detail.TraceId IS NOT NULL
      AND trace.Id IS NULL
)
BEGIN
    RAISERROR(
        'Cannot update the stock trace foreign key: ProductStockTraceDetail contains TraceId values with no matching ProductStockTrace.',
        16,
        1
    );
    RETURN;
END;

BEGIN TRY
    BEGIN TRANSACTION;

    IF EXISTS
    (
        SELECT 1
        FROM sys.foreign_keys
        WHERE name = N'FK_ProductStockTraceDetail_ProductStockTraceDetail'
          AND parent_object_id = OBJECT_ID(N'dbo.ProductStockTraceDetail')
    )
    BEGIN
        ALTER TABLE dbo.ProductStockTraceDetail
            DROP CONSTRAINT FK_ProductStockTraceDetail_ProductStockTraceDetail;
    END;

    IF EXISTS
    (
        SELECT 1
        FROM sys.foreign_keys
        WHERE name = N'FK_ProductStockTraceDetail_ProductStockTrace'
          AND parent_object_id = OBJECT_ID(N'dbo.ProductStockTraceDetail')
    )
    BEGIN
        ALTER TABLE dbo.ProductStockTraceDetail
            DROP CONSTRAINT FK_ProductStockTraceDetail_ProductStockTrace;
    END;

    ALTER TABLE dbo.ProductStockTraceDetail WITH CHECK
        ADD CONSTRAINT FK_ProductStockTraceDetail_ProductStockTrace
        FOREIGN KEY (TraceId)
        REFERENCES dbo.ProductStockTrace (Id);

    ALTER TABLE dbo.ProductStockTraceDetail
        CHECK CONSTRAINT FK_ProductStockTraceDetail_ProductStockTrace;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    DECLARE @ErrorMessage NVARCHAR(4000);
    SET @ErrorMessage = ERROR_MESSAGE();
    RAISERROR(@ErrorMessage, 16, 1);
END CATCH;

SELECT
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.referenced_object_id) AS ReferencedTable,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS ForeignKeyColumn,
    COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS ReferencedColumn
FROM sys.foreign_keys AS fk
INNER JOIN sys.foreign_key_columns AS fkc
    ON fkc.constraint_object_id = fk.object_id
WHERE fk.name = N'FK_ProductStockTraceDetail_ProductStockTrace';
