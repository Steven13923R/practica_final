<?php
require_once 'config.php';

$errores = [];
$datos = [
    'dui' => '', 'nombres' => '', 'apellidos' => '',
    'fecha_nacimiento' => '', 'sexo' => '', 'telefono' => '',
    'correo' => '', 'institucion' => '', 'promedio' => '',
    'ingreso_familiar' => '', 'id_tipo' => ''
];

// Cargar tipos de beca
$tiposBeca = $pdo->query("SELECT id_tipo, nombre, monto_mensual FROM tipos_beca WHERE activo = 1 ORDER BY nombre")->fetchAll();

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    // Recoger datos
    $datos = [
        'dui' => trim($_POST['dui'] ?? ''),
        'nombres' => trim($_POST['nombres'] ?? ''),
        'apellidos' => trim($_POST['apellidos'] ?? ''),
        'fecha_nacimiento' => $_POST['fecha_nacimiento'] ?? '',
        'sexo' => $_POST['sexo'] ?? '',
        'telefono' => trim($_POST['telefono'] ?? ''),
        'correo' => trim($_POST['correo'] ?? ''),
        'institucion' => trim($_POST['institucion'] ?? ''),
        'promedio' => $_POST['promedio'] ?? '',
        'ingreso_familiar' => $_POST['ingreso_familiar'] ?? '',
        'id_tipo' => $_POST['id_tipo'] ?? ''
    ];

    // Validaciones
    if (!preg_match('/^\d{8}-\d$/', $datos['dui'])) {
        $errores[] = "DUI inválido. Formato: 00000000-0";
    }

    if (strlen($datos['nombres']) < 2) {
        $errores[] = "Los nombres deben tener al menos 2 caracteres";
    }

    if (strlen($datos['apellidos']) < 2) {
        $errores[] = "Los apellidos deben tener al menos 2 caracteres";
    }

    // Validar edad (15-30 años)
    $fechaNac = new DateTime($datos['fecha_nacimiento']);
    $edad = $fechaNac->diff(new DateTime())->y;
    if ($edad < 15 || $edad > 30) {
        $errores[] = "La edad debe estar entre 15 y 30 años";
    }

    if (!in_array($datos['sexo'], ['M', 'F'])) {
        $errores[] = "Debe seleccionar el sexo";
    }

    if (!preg_match('/^[67]\d{3}-\d{4}$/', $datos['telefono'])) {
        $errores[] = "Teléfono inválido. Formato: 6000-0000 o 7000-0000";
    }

    if (!empty($datos['correo']) && !filter_var($datos['correo'], FILTER_VALIDATE_EMAIL)) {
        $errores[] = "Correo electrónico inválido";
    }

    if (empty($datos['institucion'])) {
        $errores[] = "La institución es obligatoria";
    }

    $promedio = filter_var($datos['promedio'], FILTER_VALIDATE_FLOAT);
    if ($promedio === false || $promedio < 0 || $promedio > 10) {
        $errores[] = "El promedio debe estar entre 0.00 y 10.00";
    }

    $ingreso = filter_var($datos['ingreso_familiar'], FILTER_VALIDATE_FLOAT);
    if ($ingreso === false || $ingreso < 0) {
        $errores[] = "El ingreso familiar debe ser un número válido";
    }

    if (empty($datos['id_tipo'])) {
        $errores[] = "Debe seleccionar un tipo de beca";
    } else {
        // Verificar que el tipo de beca existe
        $stmt = $pdo->prepare("SELECT id_tipo FROM tipos_beca WHERE id_tipo = ? AND activo = 1");
        $stmt->execute([$datos['id_tipo']]);
        if (!$stmt->fetch()) {
            $errores[] = "Tipo de beca no válido";
        }
    }

    // Si no hay errores, hacer el INTO
    if (empty($errores)) {
        try {
            $sql = "INSERT INTO aspirantes 
                    (dui, nombres, apellidos, fecha_nacimiento, sexo, telefono, 
                     correo, institucion_estudio, promedio, ingreso_familiar, id_tipo)
                    VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";
            
            $stmt = $pdo->prepare($sql);
            $stmt->execute([
                $datos['dui'],
                $datos['nombres'],
                $datos['apellidos'],
                $datos['fecha_nacimiento'],
                $datos['sexo'],
                $datos['telefono'],
                empty($datos['correo']) ? null : $datos['correo'],
                $datos['institucion'],
                $promedio,
                $ingreso,
                $datos['id_tipo']
            ]);

            $idAspirante = $pdo->lastInsertId();
            header("Location: confirmacion.php?id=" . $idAspirante);
            exit;
        } catch (PDOException $e) {
            if ($e->getCode() == 23000) {
                $errores[] = "Ya existe un aspirante con ese DUI";
            } else {
                $errores[] = "Error al guardar: " . $e->getMessage();
            }
        }
    }
}
?>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>SISTEMA BECARIO 2026 - Inscripción</title>
    <link rel="stylesheet" href="css\estilo.css">
</head>
<body>
    <div class="container">
        <header>
            <h1>Sistema Becario Lourdes 2026</h1>
            <p>Completa tus datos para inscribirte. Todos los campos marcados con * son obligatorios.</p>
        </header>

        <?php if (!empty($errores)): ?>
            <div class="alerta-error">
                <ul>
                    <?php foreach ($errores as $error): ?>
                        <li><?= htmlspecialchars($error) ?></li>
                    <?php endforeach; ?>
                </ul>
            </div>
        <?php endif; ?>

        <form method="POST" action="" novalidate>
            <fieldset>
                <legend>Datos Personales</legend>

                <div class="form-group">
                    <label for="dui">DUI *</label>
                    <input type="text" id="dui" name="dui" 
                           value="<?= htmlspecialchars($datos['dui']) ?>"
                           maxlength="10" pattern="\d{8}-\d" 
                           placeholder="00000000-0" required>
                    <small>Formato: 00000000-0</small>
                </div>

                <div class="form-row">
                    <div class="form-group">
                        <label for="nombres">Nombres *</label>
                        <input type="text" id="nombres" name="nombres" 
                               value="<?= htmlspecialchars($datos['nombres']) ?>"
                               maxlength="60" required>
                    </div>

                    <div class="form-group">
                        <label for="apellidos">Apellidos *</label>
                        <input type="text" id="apellidos" name="apellidos" 
                               value="<?= htmlspecialchars($datos['apellidos']) ?>"
                               maxlength="60" required>
                    </div>
                </div>

                <div class="form-row">
                    <div class="form-group">
                        <label for="fecha_nacimiento">Fecha de nacimiento *</label>
                        <input type="date" id="fecha_nacimiento" name="fecha_nacimiento" 
                               value="<?= htmlspecialchars($datos['fecha_nacimiento']) ?>"
                               min="<?= date('Y-m-d', strtotime('-30 years')) ?>"
                               max="<?= date('Y-m-d', strtotime('-15 years')) ?>"
                               required>
                    </div>

                    <div class="form-group">
                        <label>Sexo *</label>
                        <div class="radio-group">
                            <label>
                                <input type="radio" name="sexo" value="F" 
                                       <?= $datos['sexo'] === 'F' ? 'checked' : '' ?> required>
                                Femenino
                            </label>
                            <label>
                                <input type="radio" name="sexo" value="M" 
                                       <?= $datos['sexo'] === 'M' ? 'checked' : '' ?>>
                                Masculino
                            </label>
                        </div>
                    </div>
                </div>
            </fieldset>

            <fieldset>
                <legend>Contacto</legend>

                <div class="form-row">
                    <div class="form-group">
                        <label for="telefono">Teléfono *</label>
                        <input type="tel" id="telefono" name="telefono" 
                               value="<?= htmlspecialchars($datos['telefono']) ?>"
                               pattern="[67]\d{3}-\d{4}" 
                               placeholder="6000-0000" required>
                    </div>

                    <div class="form-group">
                        <label for="correo">Correo electrónico</label>
                        <input type="email" id="correo" name="correo" 
                               value="<?= htmlspecialchars($datos['correo']) ?>"
                               placeholder="aspirante@correo.com">
                    </div>
                </div>
            </fieldset>

            <fieldset>
                <legend>Datos Académicos y Económicos</legend>

                <div class="form-group">
                    <label for="institucion">Institución donde estudias *</label>
                    <input type="text" id="institucion" name="institucion" 
                           value="<?= htmlspecialchars($datos['institucion']) ?>"
                           maxlength="100" required>
                </div>

                <div class="form-row">
                    <div class="form-group">
                        <label for="promedio">Promedio *</label>
                        <input type="number" id="promedio" name="promedio" 
                               value="<?= htmlspecialchars($datos['promedio']) ?>"
                               step="0.01" min="0" max="10" 
                               placeholder="0.00 - 10.00" required>
                        <small>0.00 — 10.00</small>
                    </div>

                    <div class="form-group">
                        <label for="ingreso_familiar">Ingreso familiar *</label>
                        <input type="number" id="ingreso_familiar" name="ingreso_familiar" 
                               value="<?= htmlspecialchars($datos['ingreso_familiar']) ?>"
                               step="0.01" min="0" 
                               placeholder="USD mensuales" required>
                        <small>USD mensuales</small>
                    </div>

                    <div class="form-group">
                        <label for="id_tipo">Tipo de beca *</label>
                        <select id="id_tipo" name="id_tipo" required>
                            <option value="">-- Seleccionar Tipo --</option>
                            <?php foreach ($tiposBeca as $tipo): ?>
                                <option value="<?= $tipo['id_tipo'] ?>" 
                                        <?= $datos['id_tipo'] == $tipo['id_tipo'] ? 'selected' : '' ?>>
                                    <?= htmlspecialchars($tipo['nombre']) ?> — $<?= number_format($tipo['monto_mensual'], 2) ?>
                                </option>
                            <?php endforeach; ?>
                        </select>
                    </div>
                </div>
            </fieldset>

            <div class="form-actions">
                <button type="reset" class="btn-limpiar">Limpiar</button>
                <button type="submit" class="btn-enviar">Enviar inscripción</button>
            </div>
        </form>
    </div>
</body>
</html>