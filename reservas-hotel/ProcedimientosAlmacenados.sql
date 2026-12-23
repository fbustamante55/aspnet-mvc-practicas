USE [CasoEstudio]
GO

-- Consulta los tipos de habitaciones (para la lista desplegable)
CREATE OR ALTER PROCEDURE [dbo].[ConsultarTiposHabitaciones]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT	TipoHabitacion,
			DescripcionTipo
	FROM	dbo.TiposHabitaciones
	ORDER BY TipoHabitacion
END
GO

-- Consulta todas las reservas registradas con la descripción del tipo de habitación
CREATE OR ALTER PROCEDURE [dbo].[ConsultarReservas]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT	R.FechaReserva,
			R.MontoTotal,
			T.DescripcionTipo,
			R.NumeroHabitacion
	FROM	dbo.Reservas R
	INNER JOIN dbo.TiposHabitaciones T ON R.TipoHabitacion = T.TipoHabitacion
	ORDER BY R.FechaReserva DESC
END
GO

-- Registra una reserva validando las reglas de negocio
-- Retorna:  1 = registrada
--          -1 = el tipo de habitación no existe
--          -2 = ya existen 3 reservas para el tipo de habitación
-- @FechaReserva: fecha y hora actual capturada por la aplicación al registrar
CREATE OR ALTER PROCEDURE [dbo].[RegistrarReserva]
	@NumeroHabitacion	VARCHAR(10),
	@FechaReserva		DATETIME,
	@MontoTotal			DECIMAL(10,2),
	@TipoHabitacion		INT
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRANSACTION

	IF NOT EXISTS (SELECT 1 FROM dbo.TiposHabitaciones WHERE TipoHabitacion = @TipoHabitacion)
	BEGIN
		ROLLBACK TRANSACTION
		SELECT -1 AS Resultado
		RETURN
	END

	-- UPDLOCK/HOLDLOCK evita que dos registros simultáneos superen el límite
	IF (SELECT COUNT(*) FROM dbo.Reservas WITH (UPDLOCK, HOLDLOCK) WHERE TipoHabitacion = @TipoHabitacion) >= 3
	BEGIN
		ROLLBACK TRANSACTION
		SELECT -2 AS Resultado
		RETURN
	END

	INSERT INTO dbo.Reservas (NumeroHabitacion, FechaReserva, MontoTotal, TipoHabitacion)
	VALUES (@NumeroHabitacion, @FechaReserva, @MontoTotal, @TipoHabitacion)

	COMMIT TRANSACTION

	SELECT 1 AS Resultado
END
GO
