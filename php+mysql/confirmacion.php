<?php
require_once 'config.php';

$id = filter_var($_GET['id'] ?? 0, FILTER_VALIDATE_INT);

if (!$id) {
    header("Location: inscripcion.php");
    exit;
}

$stmt = $pdo->prepare("SELECT a.nombres, a.apellidos, tb.nombre as beca 
                       FROM aspirantes a 
                       JOIN tipos_beca tb ON a.id_tipo = tb.id_tipo 
                       WHERE a.id_aspirante = ?");
$stmt->execute([$id]);
$aspirante = $stmt->fetch();

if (!$aspirante) {
    header("Location: inscripcion.php");
    exit;
}
?>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Inscripción Exitosa</title>
    <link rel="stylesheet" href="css/estilo.css">
</head>
<body>
    <div class="container">
        <div class="mensaje-exito">
            <h1>¡Inscripción Exitosa!</h1>
            <p>Gracias <strong><?= htmlspecialchars($aspirante['nombres'] . ' ' . $aspirante['apellidos']) ?></strong></p>
            <p>Tu solicitud para la beca <strong><?= htmlspecialchars($aspirante['beca']) ?></strong> ha sido registrada.</p>
            <p>Número de registro: <strong>#<?= $id ?></strong></p>
            <a href="inscripcion.php" class="btn-enviar">Nueva inscripción</a>
        </div>
    </div>
</body>
</html>