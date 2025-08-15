CREATE TABLE Users(
	id INT IDENTITY(1, 1) PRIMARY KEY,
	Nickname VARCHAR(50) NOT NULL,
	Passwd VARBINARY(225) NOT NULL,
	Created_at DATETIMEOFFSET DEFAULT SYSDATETIMEOFFSET()
);
GO

DECLARE @SecretPhrase VARCHAR(100) = 'HalaMadrid';
DECLARE @Passwd NVARCHAR(50) = 'vinicius';

INSERT INTO Users(Nickname, Passwd) Values
('jade', EncryptByPassPhrase(@SecretPhrase, @Passwd));

-- ============ READ ==============

CREATE PROCEDURE SP_ReadUsers
AS
BEGIN
    BEGIN TRY
        -- Intentamos ejecutar la consulta
        SELECT id, Nickname, Passwd, Created_at FROM Users;
    END TRY
    BEGIN CATCH
        -- Si ocurre un error, lo capturamos
        DECLARE @ErrorMessage NVARCHAR(4000);
        DECLARE @ErrorSeverity INT;
        DECLARE @ErrorState INT;

        -- Obtenemos información del error
        SET @ErrorMessage = ERROR_MESSAGE();
        SET @ErrorSeverity = ERROR_SEVERITY();
        SET @ErrorState = ERROR_STATE();

        -- Mostramos el error
        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END


-- ============ INSERT ==============

CREATE PROCEDURE SP_InsertUsers(
    @Nickname VARCHAR(50),
    @Passwd VARCHAR(50)
)
AS
BEGIN
    BEGIN TRY
        DECLARE @SecretPhrase VARCHAR(100) = 'HalaMadrid';
        INSERT INTO Users(Nickname, Passwd)
        VALUES(
            @Nickname,
            ENCRYPTBYPASSPHRASE(@SecretPhrase, @Passwd)
        )
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(4000);
        DECLARE @ErrorSeverity INT;
        DECLARE @ErrorState INT;
        
        SET @ErrorMessage = ERROR_MESSAGE();
        SET @ErrorSeverity = ERROR_SEVERITY();
        SET @ErrorState = ERROR_STATE();

        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)
    END CATCH
END

-- ============ UPDATE ==============
CREATE PROCEDURE SP_UpdateUsers(
    @id INT,
    @Nickname VARCHAR(50),
    @Passwd NVARCHAR(50)
)
AS
BEGIN
    BEGIN TRY
        DECLARE @SecretPhrase VARCHAR(100) = 'HalaMadrid'
        UPDATE Users
        SET
            Nickname = @Nickname,
            Passwd = ENCRYPTBYPASSPHRASE(@SecretPhrase, @Passwd)
        WHERE id = @id
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(4000);
        DECLARE @ErrorSeverity INT;
        DECLARE @ErrorState INT;

        SET @ErrorMessage = ERROR_MESSAGE();
        SET @ErrorSeverity = ERROR_SEVERITY();
        SET @ErrorState = ERROR_STATE();

        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)
    END CATCH
END

-- ============ DELETE ==============
CREATE PROCEDURE SP_DeleteUsers(
    @id INT
)
AS
BEGIN
    BEGIN TRY
        DELETE FROM Users WHERE id = @id;
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(4000);
        DECLARE @ErrorSeverity INT;
        DECLARE @ErrorState INT;

        SET @ErrorMessage = ERROR_MESSAGE();
        SET @ErrorSeverity = ERROR_SEVERITY();
        SET @ErrorState = ERROR_STATE();

        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)
    END CATCH
END

select * from Users;