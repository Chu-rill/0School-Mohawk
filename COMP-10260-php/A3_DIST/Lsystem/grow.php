<?php 
// I Churchill Daniel, 000983683, certify that this material is my original work.
// No other person's work has been used without suitable acknowledgment and I have not made my work available to anyone else.
/**
 *
 * @author Churchill Daniel
 * @version 202635.00
 * @package COMP 10260 Assignment 3
 */
session_start();

$plant = $_SESSION["plant"] ?? "";
$step = $_SESSION["stepCount"] ?? 0;
$max = $_SESSION["steps"] ?? 0;
$data = file_get_contents("patterns.json");

$patterns = json_decode($data,true);
$pattern = filter_input(INPUT_POST,"pattern",FILTER_VALIDATE_INT);

if($plant === ""){
    $output = [
        "msg" => "No seed has been planted",
        "debug" => "no seed in the session"
    ];

    echo json_encode($output);
}elseif($step >= $max){
    $output = [
        "msg" => "The plant is already at max size",
        "debug" => "step $step of $max"
    ];

    echo json_encode($output);
}elseif ($pattern === false || $pattern === null || !isset($patterns[$pattern])) {
    $output = [
        "msg" => "Invalid pattern selected",
        "debug" => "pattern not in the json file"
    ];

    echo json_encode($output);
}else{
    $plant = strtr($plant, $patterns[$pattern]);
    $_SESSION['plant'] = $plant;
    $_SESSION['stepCount'] = ++$step;

    $output = [
        "plant" => $plant,
        "msg" => "Grew to step $step of $max",
        "debug" =>  "step $step, pattern $pattern"
    ];

    echo json_encode($output);
}

?>
