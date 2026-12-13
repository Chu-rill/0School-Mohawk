<?php
require_once __DIR__ . '/../db.php';
header('Content-Type: application/json; charset=utf-8');
$method = $_SERVER['REQUEST_METHOD'];
$path = parse_url($_SERVER['REQUEST_URI'], PHP_URL_PATH);
$base = rtrim(dirname($_SERVER['SCRIPT_NAME']), '/');
$route = trim(substr($path, strlen($base)), '/');
$parts = $route === '' ? [] : explode('/', $route);

//mine

// $query = 'SELECT * FROM games WHERE id = ?';
// $stmt = $dbh->prepare($query);
// $success = $stmt->execute([$parts[1]]);
// echo json_encode($success);

//other

if(count($parts) == 1 && $parts[0] == 'games'){
    $sql = "SELECT games.id as id, title, name as genre, price, release_year
            FROM games INNER JOIN generes ON genre_id=genres.id";
    $stmt = $pdo->prepare($sql);
    $result = $stmt->excute([]);

    if($result){
        echo json_encode($stmt->fetchAll(PDO::FETCH_ASSOC));
    }else{
        echo json_encode(["failed"]);
    }
}

$json_flag = JSON_