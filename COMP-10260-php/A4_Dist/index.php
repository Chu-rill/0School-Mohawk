<?php
/**
 * I Churchill Daniel, 000983683, certify that this material is my original work.
 * No other person's work has been used without suitable acknowledgment and I have not made my work available to anyone else
 * Controller for the dungeon game. Reads the action from the URL
 * (start, turn/left, turn/right, goto/{room}), updates
 * the player's position in the session, and shows the right view.
 *
 * @author Churchill Daniel
 * @version 202635.00
 * @package COMP 10260 Assignment 4
 */
session_start();

require 'model.php';


$TPL = [];
$TPL['base_path'] = rtrim(dirname($_SERVER['SCRIPT_NAME']), '/\\') . '/';

$url = parse_url($_SERVER['REQUEST_URI'], PHP_URL_PATH);
$url = trim(substr($url, strlen($TPL['base_path'])), '/');

if (strpos($url, 'goto/') === 0 && !empty($_SESSION['started'])) {
    $roomId = substr($url, 5);
    moveForward($roomId);
}else{
    switch($url){
        case "":
            resetSession();
            break;
        case "start":
            start();
            break;
        case "turn/right":
            changeDirection("right");
            break;
        case "turn/left":
            changeDirection("left");
            break;
        default:
            echo "Invalid Input";
    }
}

if (empty($_SESSION['started'])) {
    include 'view.entrance.php';
} else{
    $room = getRoom($_SESSION['room']);
    $TPL['dungeon_background'] = getBackground($room, $_SESSION['orientation']);
    $TPL['forward'] = getForward($room, $_SESSION['orientation']);

    if (isset($room['encounter_id'])) {
        $encounter = getEncounter($_SESSION['room']);
        if($encounter){
            $TPL['encounter'] = $encounter;
        }
    }

    include 'view.dungeon.php';
}


?>