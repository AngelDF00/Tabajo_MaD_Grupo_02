-- Corrige solo los textos de demostracion insertados con una pagina de codigos incorrecta.
-- NCHAR evita depender de la codificacion con la que se ejecute este archivo.
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

UPDATE dbo.Usuario
SET Nombre = NCHAR(193) + N'ngel'
WHERE Login = N'demo_angel'
  AND Nombre = NCHAR(195) + NCHAR(129) + N'ngel';

UPDATE dbo.Usuario
SET Pais = N'Espa' + NCHAR(241) + N'a'
WHERE Login IN (N'demo_angel', N'demo_diego', N'demo_marcos')
  AND Pais = N'Espa' + NCHAR(195) + NCHAR(177) + N'a';

UPDATE dbo.Categoria
SET Nombre = N'Electr' + NCHAR(243) + N'nica'
WHERE Nombre = N'Electr' + NCHAR(195) + NCHAR(179) + N'nica';

UPDATE p
SET Nombre = N'Teclado mec' + NCHAR(225) + N'nico (demo)'
FROM dbo.Producto AS p
INNER JOIN dbo.Usuario AS u ON u.UsuarioId = p.VendedorId
WHERE u.Login = N'demo_diego'
  AND p.Nombre = N'Teclado mec' + NCHAR(195) + NCHAR(161) + N'nico (demo)';

UPDATE c
SET Texto = N'Muy c' + NCHAR(243) + N'moda para trayectos cortos.'
FROM dbo.Comentario AS c
INNER JOIN dbo.Usuario AS u ON u.UsuarioId = c.AutorId
WHERE u.Login = N'demo_diego'
  AND c.Texto = N'Muy c' + NCHAR(195) + NCHAR(179) + N'moda para trayectos cortos.';

UPDATE v
SET Comentario = N'Buena comunicaci' + NCHAR(243) + N'n (demo).'
FROM dbo.Valoracion AS v
INNER JOIN dbo.Usuario AS u ON u.UsuarioId = v.AutorId
WHERE u.Login = N'demo_marcos'
  AND v.Comentario = N'Buena comunicaci' + NCHAR(195) + NCHAR(179) + N'n (demo).';

COMMIT TRANSACTION;
