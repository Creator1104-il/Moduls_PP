/*
  ComfortFurniture - database creation and initial data load
  Generated from the five supplied import workbooks.
  Text cleanup performed: non-breaking spaces converted to ordinary spaces; leading/trailing spaces removed.
  The script does not delete an existing database or existing user data.
*/
SET NOCOUNT ON;
GO
IF DB_ID(N'ComfortFurniture') IS NOT NULL
BEGIN
    ;THROW 50001, N'База ComfortFurniture уже существует. Скрипт остановлен, чтобы не удалить существующие данные.', 1;
END;
GO
CREATE DATABASE ComfortFurniture;
GO
USE ComfortFurniture;
GO
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    CREATE TABLE dbo.ProductTypes
    (
        ProductTypeId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProductTypes PRIMARY KEY,
        ProductTypeName NVARCHAR(100) NOT NULL CONSTRAINT UQ_ProductTypes_ProductTypeName UNIQUE,
        Coefficient DECIMAL(10,4) NOT NULL,
        CONSTRAINT CK_ProductTypes_Coefficient CHECK (Coefficient > 0)
    );

    CREATE TABLE dbo.MaterialTypes
    (
        MaterialTypeId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MaterialTypes PRIMARY KEY,
        MaterialTypeName NVARCHAR(150) NOT NULL CONSTRAINT UQ_MaterialTypes_MaterialTypeName UNIQUE,
        LossRate DECIMAL(8,5) NOT NULL,
        CONSTRAINT CK_MaterialTypes_LossRate CHECK (LossRate >= 0 AND LossRate < 1)
    );

    CREATE TABLE dbo.WorkshopTypes
    (
        WorkshopTypeId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_WorkshopTypes PRIMARY KEY,
        WorkshopTypeName NVARCHAR(100) NOT NULL CONSTRAINT UQ_WorkshopTypes_WorkshopTypeName UNIQUE
    );

    CREATE TABLE dbo.Workshops
    (
        WorkshopId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Workshops PRIMARY KEY,
        WorkshopName NVARCHAR(200) NOT NULL CONSTRAINT UQ_Workshops_WorkshopName UNIQUE,
        WorkshopTypeId INT NOT NULL,
        WorkersCount INT NOT NULL,
        CONSTRAINT CK_Workshops_WorkersCount CHECK (WorkersCount > 0),
        CONSTRAINT FK_Workshops_WorkshopTypes FOREIGN KEY (WorkshopTypeId)
            REFERENCES dbo.WorkshopTypes(WorkshopTypeId)
    );

    CREATE TABLE dbo.Products
    (
        ProductId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
        Article NVARCHAR(50) NOT NULL,
        ProductTypeId INT NOT NULL,
        ProductName NVARCHAR(200) NOT NULL,
        MinPartnerPrice DECIMAL(18,2) NOT NULL,
        MainMaterialTypeId INT NOT NULL,
        CONSTRAINT CK_Products_MinPartnerPrice CHECK (MinPartnerPrice >= 0),
        CONSTRAINT FK_Products_ProductTypes FOREIGN KEY (ProductTypeId)
            REFERENCES dbo.ProductTypes(ProductTypeId),
        CONSTRAINT FK_Products_MaterialTypes FOREIGN KEY (MainMaterialTypeId)
            REFERENCES dbo.MaterialTypes(MaterialTypeId)
    );

    CREATE TABLE dbo.ProductWorkshops
    (
        ProductId INT NOT NULL,
        WorkshopId INT NOT NULL,
        ProductionTimeHours DECIMAL(6,2) NOT NULL,
        CONSTRAINT PK_ProductWorkshops PRIMARY KEY (ProductId, WorkshopId),
        CONSTRAINT CK_ProductWorkshops_ProductionTimeHours CHECK (ProductionTimeHours >= 0),
        CONSTRAINT FK_ProductWorkshops_Products FOREIGN KEY (ProductId)
            REFERENCES dbo.Products(ProductId),
        CONSTRAINT FK_ProductWorkshops_Workshops FOREIGN KEY (WorkshopId)
            REFERENCES dbo.Workshops(WorkshopId)
    );

    -- Product type coefficients used by the raw-material calculation in Module 4.
    INSERT INTO dbo.ProductTypes (ProductTypeName, Coefficient) VALUES
        (N'Гостиные', 3.5000),
        (N'Прихожие', 5.6000),
        (N'Мягкая мебель', 3.0000),
        (N'Кровати', 4.7000),
        (N'Шкафы', 1.5000),
        (N'Комоды', 2.3000);

    -- Material loss rates from Material_type_import.xlsx; values are fractions (for example 0.008 = 0.8%).
    INSERT INTO dbo.MaterialTypes (MaterialTypeName, LossRate) VALUES
        (N'Мебельный щит из массива дерева', 0.00800),
        (N'Ламинированное ДСП', 0.00700),
        (N'Фанера', 0.00550),
        (N'МДФ', 0.00300);

    INSERT INTO dbo.WorkshopTypes (WorkshopTypeName) VALUES
        (N'Проектирование'),
        (N'Обработка'),
        (N'Сушка'),
        (N'Сборка');

    INSERT INTO dbo.Workshops (WorkshopName, WorkshopTypeId, WorkersCount)
    SELECT src.WorkshopName, wt.WorkshopTypeId, src.WorkersCount
    FROM (VALUES
        (N'Проектный', N'Проектирование', 4),
        (N'Расчетный', N'Проектирование', 5),
        (N'Раскроя', N'Обработка', 5),
        (N'Обработки', N'Обработка', 6),
        (N'Сушильный', N'Сушка', 3),
        (N'Покраски', N'Обработка', 5),
        (N'Столярный', N'Обработка', 7),
        (N'Изготовления изделий из искусственного камня и композитных материалов', N'Обработка', 3),
        (N'Изготовления мягкой мебели', N'Обработка', 5),
        (N'Монтажа стеклянных, зеркальных вставок и других изделий', N'Сборка', 2),
        (N'Сборки', N'Сборка', 6),
        (N'Упаковки', N'Сборка', 4)
    ) AS src(WorkshopName, WorkshopTypeName, WorkersCount)
    INNER JOIN dbo.WorkshopTypes AS wt ON wt.WorkshopTypeName = src.WorkshopTypeName;

    INSERT INTO dbo.Products (Article, ProductTypeId, ProductName, MinPartnerPrice, MainMaterialTypeId)
    SELECT src.Article, pt.ProductTypeId, src.ProductName, src.MinPartnerPrice, mt.MaterialTypeId
    FROM (VALUES
        (N'1549922', N'Гостиные', N'Комплект мебели для гостиной Ольха горная', 160507.00, N'Мебельный щит из массива дерева'),
        (N'1018556', N'Гостиные', N'Стенка для гостиной Вишня темная', 216907.00, N'Мебельный щит из массива дерева'),
        (N'3028272', N'Прихожие', N'Прихожая Венге Винтаж', 24970.00, N'Ламинированное ДСП'),
        (N'3029272', N'Прихожие', N'Тумба с вешалкой Дуб натуральный', 18206.00, N'Ламинированное ДСП'),
        (N'3028248', N'Прихожие', N'Прихожая-комплект Дуб темный', 177509.00, N'Мебельный щит из массива дерева'),
        (N'7118827', N'Мягкая мебель', N'Диван-кровать угловой Книжка', 85900.00, N'Мебельный щит из массива дерева'),
        (N'7137981', N'Мягкая мебель', N'Диван модульный Телескоп', 75900.00, N'Мебельный щит из массива дерева'),
        (N'7029787', N'Мягкая мебель', N'Диван-кровать Соло', 120345.00, N'Мебельный щит из массива дерева'),
        (N'7758953', N'Мягкая мебель', N'Детский диван Выкатной', 25990.00, N'Фанера'),
        (N'6026662', N'Кровати', N'Кровать с подъемным механизмом с матрасом 1600х2000 Венге', 69500.00, N'Мебельный щит из массива дерева'),
        (N'6159043', N'Кровати', N'Кровать с матрасом 90х2000 Венге', 55600.00, N'Ламинированное ДСП'),
        (N'6588376', N'Кровати', N'Кровать универсальная Дуб натуральный', 37900.00, N'Ламинированное ДСП'),
        (N'6758375', N'Кровати', N'Кровать с ящиками Ясень белый', 46750.00, N'Фанера'),
        (N'2759324', N'Шкафы', N'Шкаф-купе 3-х дверный Сосна белая', 131560.00, N'Ламинированное ДСП'),
        (N'2118827', N'Шкафы', N'Стеллаж Бук натуральный', 38700.00, N'Мебельный щит из массива дерева'),
        (N'2559898', N'Шкафы', N'Шкаф 4 дверный с ящиками Ясень серый', 160151.00, N'Фанера'),
        (N'2259474', N'Шкафы', N'Шкаф-пенал Береза белый', 40500.00, N'Фанера'),
        (N'4115947', N'Комоды', N'Комод 6 ящиков Вишня светлая', 61235.00, N'Мебельный щит из массива дерева'),
        (N'4033136', N'Комоды', N'Комод 4 ящика Вишня светлая', 41200.00, N'Мебельный щит из массива дерева'),
        (N'4028048', N'Комоды', N'Тумба под ТВ', 12350.00, N'МДФ')
    ) AS src(Article, ProductTypeName, ProductName, MinPartnerPrice, MaterialTypeName)
    INNER JOIN dbo.ProductTypes AS pt ON pt.ProductTypeName = src.ProductTypeName
    INNER JOIN dbo.MaterialTypes AS mt ON mt.MaterialTypeName = src.MaterialTypeName;

    INSERT INTO dbo.ProductWorkshops (ProductId, WorkshopId, ProductionTimeHours)
    SELECT p.ProductId, w.WorkshopId, src.ProductionTimeHours
    FROM (VALUES
        (N'Кровать с подъемным механизмом с матрасом 1600х2000 Венге', N'Изготовления изделий из искусственного камня и композитных материалов', 2.00),
        (N'Тумба под ТВ', N'Изготовления изделий из искусственного камня и композитных материалов', 2.70),
        (N'Диван-кровать угловой Книжка', N'Изготовления мягкой мебели', 4.20),
        (N'Диван модульный Телескоп', N'Изготовления мягкой мебели', 4.50),
        (N'Диван-кровать Соло', N'Изготовления мягкой мебели', 4.70),
        (N'Детский диван Выкатной', N'Изготовления мягкой мебели', 4.00),
        (N'Кровать с матрасом 90х2000 Венге', N'Изготовления мягкой мебели', 5.50),
        (N'Стенка для гостиной Вишня темная', N'Монтажа стеклянных, зеркальных вставок и других изделий', 0.30),
        (N'Прихожая Венге Винтаж', N'Монтажа стеклянных, зеркальных вставок и других изделий', 0.50),
        (N'Прихожая-комплект Дуб темный', N'Монтажа стеклянных, зеркальных вставок и других изделий', 0.30),
        (N'Кровать с подъемным механизмом с матрасом 1600х2000 Венге', N'Монтажа стеклянных, зеркальных вставок и других изделий', 0.50),
        (N'Шкаф-купе 3-х дверный Сосна белая', N'Монтажа стеклянных, зеркальных вставок и других изделий', 0.50),
        (N'Тумба под ТВ', N'Монтажа стеклянных, зеркальных вставок и других изделий', 1.00),
        (N'Комплект мебели для гостиной Ольха горная', N'Обработки', 0.50),
        (N'Стенка для гостиной Вишня темная', N'Обработки', 0.30),
        (N'Прихожая Венге Винтаж', N'Обработки', 0.50),
        (N'Тумба с вешалкой Дуб натуральный', N'Обработки', 0.50),
        (N'Прихожая-комплект Дуб темный', N'Обработки', 0.50),
        (N'Диван-кровать угловой Книжка', N'Обработки', 0.50),
        (N'Диван модульный Телескоп', N'Обработки', 0.50),
        (N'Диван-кровать Соло', N'Обработки', 0.50),
        (N'Детский диван Выкатной', N'Обработки', 0.30),
        (N'Кровать с подъемным механизмом с матрасом 1600х2000 Венге', N'Обработки', 0.60),
        (N'Кровать с матрасом 90х2000 Венге', N'Обработки', 1.00),
        (N'Кровать универсальная Дуб натуральный', N'Обработки', 0.80),
        (N'Кровать с ящиками Ясень белый', N'Обработки', 2.00),
        (N'Шкаф-купе 3-х дверный Сосна белая', N'Обработки', 0.50),
        (N'Стеллаж Бук натуральный', N'Обработки', 0.30),
        (N'Шкаф 4 дверный с ящиками Ясень серый', N'Обработки', 1.50),
        (N'Шкаф-пенал Береза белый', N'Обработки', 1.00),
        (N'Комод 6 ящиков Вишня светлая', N'Обработки', 0.50),
        (N'Комод 4 ящика Вишня светлая', N'Обработки', 0.40),
        (N'Тумба под ТВ', N'Обработки', 0.50),
        (N'Комплект мебели для гостиной Ольха горная', N'Покраски', 0.30),
        (N'Стенка для гостиной Вишня темная', N'Покраски', 0.40),
        (N'Прихожая-комплект Дуб темный', N'Покраски', 0.50),
        (N'Диван-кровать угловой Книжка', N'Покраски', 0.50),
        (N'Диван модульный Телескоп', N'Покраски', 1.00),
        (N'Диван-кровать Соло', N'Покраски', 0.50),
        (N'Детский диван Выкатной', N'Покраски', 0.50),
        (N'Кровать с подъемным механизмом с матрасом 1600х2000 Венге', N'Покраски', 0.40),
        (N'Кровать с ящиками Ясень белый', N'Покраски', 1.50),
        (N'Стеллаж Бук натуральный', N'Покраски', 1.00),
        (N'Шкаф-пенал Береза белый', N'Покраски', 2.50),
        (N'Комод 6 ящиков Вишня светлая', N'Покраски', 1.00),
        (N'Комод 4 ящика Вишня светлая', N'Покраски', 0.40),
        (N'Тумба под ТВ', N'Покраски', 0.50),
        (N'Комплект мебели для гостиной Ольха горная', N'Проектный', 1.00),
        (N'Стенка для гостиной Вишня темная', N'Проектный', 1.00),
        (N'Прихожая-комплект Дуб темный', N'Проектный', 1.50),
        (N'Диван-кровать Соло', N'Проектный', 0.50),
        (N'Шкаф-купе 3-х дверный Сосна белая', N'Проектный', 2.00),
        (N'Стеллаж Бук натуральный', N'Проектный', 1.00),
        (N'Тумба под ТВ', N'Проектный', 1.00),
        (N'Комплект мебели для гостиной Ольха горная', N'Раскроя', 1.00),
        (N'Стенка для гостиной Вишня темная', N'Раскроя', 1.00),
        (N'Прихожая Венге Винтаж', N'Раскроя', 1.00),
        (N'Тумба с вешалкой Дуб натуральный', N'Раскроя', 1.00),
        (N'Прихожая-комплект Дуб темный', N'Раскроя', 1.00),
        (N'Диван-кровать угловой Книжка', N'Раскроя', 1.00),
        (N'Диван модульный Телескоп', N'Раскроя', 1.00),
        (N'Диван-кровать Соло', N'Раскроя', 0.50),
        (N'Детский диван Выкатной', N'Раскроя', 0.70),
        (N'Кровать с подъемным механизмом с матрасом 1600х2000 Венге', N'Раскроя', 1.00),
        (N'Кровать с матрасом 90х2000 Венге', N'Раскроя', 1.00),
        (N'Кровать универсальная Дуб натуральный', N'Раскроя', 1.10),
        (N'Кровать с ящиками Ясень белый', N'Раскроя', 2.00),
        (N'Шкаф-купе 3-х дверный Сосна белая', N'Раскроя', 1.00),
        (N'Стеллаж Бук натуральный', N'Раскроя', 1.00),
        (N'Шкаф 4 дверный с ящиками Ясень серый', N'Раскроя', 1.00),
        (N'Шкаф-пенал Береза белый', N'Раскроя', 1.00),
        (N'Комод 6 ящиков Вишня светлая', N'Раскроя', 1.00),
        (N'Комод 4 ящика Вишня светлая', N'Раскроя', 1.00),
        (N'Тумба под ТВ', N'Раскроя', 0.60),
        (N'Комплект мебели для гостиной Ольха горная', N'Расчетный', 0.40),
        (N'Стенка для гостиной Вишня темная', N'Расчетный', 1.00),
        (N'Прихожая-комплект Дуб темный', N'Расчетный', 0.50),
        (N'Диван-кровать Соло', N'Расчетный', 0.50),
        (N'Шкаф-купе 3-х дверный Сосна белая', N'Расчетный', 1.00),
        (N'Стеллаж Бук натуральный', N'Расчетный', 0.70),
        (N'Тумба под ТВ', N'Расчетный', 0.40),
        (N'Стенка для гостиной Вишня темная', N'Сборки', 1.00),
        (N'Прихожая Венге Винтаж', N'Сборки', 1.00),
        (N'Прихожая-комплект Дуб темный', N'Сборки', 0.50),
        (N'Диван-кровать угловой Книжка', N'Сборки', 0.50),
        (N'Диван модульный Телескоп', N'Сборки', 0.30),
        (N'Кровать универсальная Дуб натуральный', N'Сборки', 0.80),
        (N'Кровать с ящиками Ясень белый', N'Сборки', 0.30),
        (N'Шкаф-купе 3-х дверный Сосна белая', N'Сборки', 1.50),
        (N'Стеллаж Бук натуральный', N'Сборки', 0.30),
        (N'Шкаф 4 дверный с ящиками Ясень серый', N'Сборки', 2.00),
        (N'Комод 6 ящиков Вишня светлая', N'Сборки', 0.30),
        (N'Тумба под ТВ', N'Сборки', 1.00),
        (N'Комплект мебели для гостиной Ольха горная', N'Столярный', 1.50),
        (N'Стенка для гостиной Вишня темная', N'Столярный', 1.00),
        (N'Прихожая-комплект Дуб темный', N'Столярный', 1.00),
        (N'Диван модульный Телескоп', N'Столярный', 0.50),
        (N'Диван-кровать Соло', N'Столярный', 0.50),
        (N'Детский диван Выкатной', N'Столярный', 1.00),
        (N'Стеллаж Бук натуральный', N'Столярный', 0.50),
        (N'Шкаф 4 дверный с ящиками Ясень серый', N'Столярный', 1.00),
        (N'Шкаф-пенал Береза белый', N'Столярный', 3.00),
        (N'Комод 6 ящиков Вишня светлая', N'Столярный', 2.00),
        (N'Комод 4 ящика Вишня светлая', N'Столярный', 2.00),
        (N'Комплект мебели для гостиной Ольха горная', N'Сушильный', 2.00),
        (N'Стенка для гостиной Вишня темная', N'Сушильный', 2.00),
        (N'Прихожая-комплект Дуб темный', N'Сушильный', 2.00),
        (N'Диван-кровать угловой Книжка', N'Сушильный', 2.00),
        (N'Диван модульный Телескоп', N'Сушильный', 2.00),
        (N'Стеллаж Бук натуральный', N'Сушильный', 2.00),
        (N'Комод 6 ящиков Вишня светлая', N'Сушильный', 2.00),
        (N'Комод 4 ящика Вишня светлая', N'Сушильный', 2.00),
        (N'Комплект мебели для гостиной Ольха горная', N'Упаковки', 0.30),
        (N'Тумба с вешалкой Дуб натуральный', N'Упаковки', 0.50),
        (N'Прихожая-комплект Дуб темный', N'Упаковки', 0.20),
        (N'Диван-кровать угловой Книжка', N'Упаковки', 0.30),
        (N'Диван модульный Телескоп', N'Упаковки', 0.20),
        (N'Диван-кровать Соло', N'Упаковки', 0.30),
        (N'Детский диван Выкатной', N'Упаковки', 0.50),
        (N'Кровать с подъемным механизмом с матрасом 1600х2000 Венге', N'Упаковки', 0.50),
        (N'Кровать с матрасом 90х2000 Венге', N'Упаковки', 0.50),
        (N'Кровать универсальная Дуб натуральный', N'Упаковки', 0.30),
        (N'Кровать с ящиками Ясень белый', N'Упаковки', 0.20),
        (N'Шкаф-купе 3-х дверный Сосна белая', N'Упаковки', 0.50),
        (N'Стеллаж Бук натуральный', N'Упаковки', 0.20),
        (N'Шкаф 4 дверный с ящиками Ясень серый', N'Упаковки', 0.50),
        (N'Шкаф-пенал Береза белый', N'Упаковки', 0.50),
        (N'Комод 6 ящиков Вишня светлая', N'Упаковки', 0.20),
        (N'Комод 4 ящика Вишня светлая', N'Упаковки', 0.20),
        (N'Тумба под ТВ', N'Упаковки', 0.30)
    ) AS src(ProductName, WorkshopName, ProductionTimeHours)
    INNER JOIN dbo.Products AS p ON p.ProductName = src.ProductName
    INNER JOIN dbo.Workshops AS w ON w.WorkshopName = src.WorkshopName;

    -- Check that all expected source records were loaded.
    IF (SELECT COUNT(*) FROM dbo.ProductTypes) <> 6
    BEGIN
        ;THROW 50002, N'Проверка не пройдена: ожидалось 6 типов продукции.', 1;
    END;
    IF (SELECT COUNT(*) FROM dbo.MaterialTypes) <> 4
    BEGIN
        ;THROW 50003, N'Проверка не пройдена: ожидалось 4 типа материала.', 1;
    END;
    IF (SELECT COUNT(*) FROM dbo.WorkshopTypes) <> 4
    BEGIN
        ;THROW 50004, N'Проверка не пройдена: ожидалось 4 типа цеха.', 1;
    END;
    IF (SELECT COUNT(*) FROM dbo.Workshops) <> 12
    BEGIN
        ;THROW 50005, N'Проверка не пройдена: ожидалось 12 цехов.', 1;
    END;
    IF (SELECT COUNT(*) FROM dbo.Products) <> 20
    BEGIN
        ;THROW 50006, N'Проверка не пройдена: ожидалось 20 товаров.', 1;
    END;
    IF (SELECT COUNT(*) FROM dbo.ProductWorkshops) <> 130
    BEGIN
        ;THROW 50007, N'Проверка не пройдена: ожидалось 130 связей продукции и цехов.', 1;
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

-- Total manufacturing time per product. CEILING guarantees a whole, non-negative number of hours.
CREATE VIEW dbo.vw_ProductProductionTime
AS
SELECT
    p.ProductId,
    CAST(CEILING(COALESCE(SUM(pw.ProductionTimeHours), 0)) AS INT) AS ProductionTimeHours
FROM dbo.Products AS p
LEFT JOIN dbo.ProductWorkshops AS pw ON pw.ProductId = p.ProductId
GROUP BY p.ProductId;
GO

-- Workshop details for a selected product; this view is used in Module 4.
CREATE VIEW dbo.vw_ProductWorkshopDetails
AS
SELECT
    pw.ProductId,
    w.WorkshopId,
    w.WorkshopName,
    w.WorkersCount,
    pw.ProductionTimeHours
FROM dbo.ProductWorkshops AS pw
INNER JOIN dbo.Workshops AS w ON w.WorkshopId = pw.WorkshopId;
GO

-- Verification: expected row counts.
SELECT N'ProductTypes' AS TableName, COUNT(*) AS TotalRows FROM dbo.ProductTypes
UNION ALL SELECT N'MaterialTypes', COUNT(*) FROM dbo.MaterialTypes
UNION ALL SELECT N'WorkshopTypes', COUNT(*) FROM dbo.WorkshopTypes
UNION ALL SELECT N'Workshops', COUNT(*) FROM dbo.Workshops
UNION ALL SELECT N'Products', COUNT(*) FROM dbo.Products
UNION ALL SELECT N'ProductWorkshops', COUNT(*) FROM dbo.ProductWorkshops;
GO

-- Preview: product list with calculated total time.
SELECT
    p.ProductId,
    p.Article,
    pt.ProductTypeName,
    p.ProductName,
    p.MinPartnerPrice,
    mt.MaterialTypeName AS MainMaterial,
    v.ProductionTimeHours
FROM dbo.Products AS p
INNER JOIN dbo.ProductTypes AS pt ON pt.ProductTypeId = p.ProductTypeId
INNER JOIN dbo.MaterialTypes AS mt ON mt.MaterialTypeId = p.MainMaterialTypeId
INNER JOIN dbo.vw_ProductProductionTime AS v ON v.ProductId = p.ProductId
ORDER BY p.ProductName;
GO
