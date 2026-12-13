<?php
/**
 * I Churchill Daniel, 000983683, certify that this material is my original work.
 * No other person's work has been used without suitable acknowledgment and I have not made my work available to anyone else
 * Model for the dungeon game. Connects to the database and holds
 * all the functions for loading rooms, turning, moving and picking
 * the background image.
 *
 * @author Churchill Daniel
 * @version 202635.00
 * @package COMP 10260 Assignment X
 */
$pdo = new PDO(
"mysql:host=localhost;dbname=sa000983683;charset=utf8mb4",
"sa000983683",
"Sa_20051108"
);
$pdo->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);



/**
 * Starts a new game: puts the player in room 22 facing north and set started to true
 */
function start(){
    $_SESSION['started'] = true;
    $_SESSION['room'] = 22;
    $_SESSION['orientation'] = "north"; 
}

/**
 * reset the started session so the entrance page shows again
 */
function resetSession(){
    unset($_SESSION['started']);
}


/**
 * Gets one room from the database.
 *
 * @param integer $roomId The id of the room to load.
 * @return An associative array with the room's data, or Boolean false if the id is invalid or the room doesn't exist.
 */
function getRoom($roomId){
    global $pdo;

    if ($roomId === null) {
        return false;
    }

    $command = "SELECT * FROM rooms WHERE room_id = ?";
    $stmt = $pdo->prepare($command);
    $stmt->execute([$roomId]);
    return $stmt->fetch(PDO::FETCH_ASSOC);
}

/**
 * Gets the encounter for a room.
 *
 * @param array $room The current room, as returned by getRoom().
 * @return An associative array with the encounter's columns, or Boolean false if the room has no encounter.
 */
function getEncounter($roomId){
    global $pdo;

     if ($roomId === null) {
        return false;
    }

    $command = "SELECT *
                FROM encounters e
                JOIN rooms r
                ON e.id = r.encounter_id
                WHERE r.room_id = ?";
    $stmt = $pdo->prepare($command);
    $stmt->execute([$roomId]);
    return $stmt->fetch(PDO::FETCH_ASSOC);


}

/**
 * Works out which directions are to the left and right of the player.
 * e.g. facing "north" gives ["west", "east"]
 *
 * @param string $dir The direction the player is facing ("north", "east", "south" or "west").
 * @return An array of two strings [left, right], or [null, null] if the direction is not valid.
 */
function getTurnDirection($dir){
    switch($dir){
        case "north":
            $Left = "west";
            $Right = "east";
            break;
        case "west":
            $Left = "south";
            $Right = "north";
            break;
        case "south":
            $Left = "east";
            $Right = "west";
            break;
        case "east":
            $Left = "north";
            $Right = "south";
            break;
        default:
            return [null,null];
    }
    $LR = [$Left,$Right];
    return $LR;

}


/**
 * Turns the player left or right.
 *
 * @param string $dir The way to turn, either "left" or "right".
 * @return Nothing (void). The orientation in the session is changed instead.
 */
function changeDirection($dir){
    $looking = $_SESSION['orientation'];
    $LR = getTurnDirection($looking);

    $Left = $LR[0];
    $Right = $LR[1];

    if($dir === "left"){
            $_SESSION['orientation'] = $Left;
    }else{
            $_SESSION['orientation'] = $Right;
    }

    
}

/**
 * Set the room session to the new roomID
 * 
 * @param int roomId the new roomId
 */
function enterRoom($roomId){
    if($roomId !== null){
        $_SESSION['room'] = $roomId;
    }
}



function getForward($room)
{
    $room = getRoom($_SESSION['room']);
    $looking = $_SESSION['orientation'];
    if(empty($room[$looking])){
         return null;
    }
    $forward = $room[$looking];
    return $forward;
}

function moveForward($roomId){
    $room = getRoom($_SESSION['room']);
    $forward = getForward($_SESSION['room']);

    if($forward == null){
        echo "Path is blocked";
    }

    if($roomId != $forward){
        echo "You can't access the room";
    }

    if(!getRoom($forward)){
        echo "Room does not exit";
    }

    $_SESSION['room'] = $forward;

}

/**
 * Picks the background image based on which sides have doors.
 * e.g. "L.png", "F.png", "LFR.png"
 *
 * @param array $room the current room
 * @param int $dir the player's direction
 * @return string the image file name
 */
function getBackground($room, $dir)
{
    [$left, $right] = getTurnDirection($dir);

    $image = "";

    if (!empty($room[strtolower($left)])) {
        $image .= 'L';
    }
    if (!empty($room[strtolower($dir)])) {
        $image .= 'F';
    }
    if ($room[strtolower($right)]) {
        $image .= 'R';
    }
    return $image . '.png';
}
?>