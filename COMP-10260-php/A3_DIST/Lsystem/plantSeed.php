<?php 
// I Churchill Daniel, 000983683, certify that this material is my original work.
// No other person's work has been used without suitable acknowledgment and I have not made my work available to anyone else.
/**
 * Accepts a POST parameter "seed" containing the initial state of the plant
  * Accepts a POST parameter "steps"  sets the max step in the simulation
 * a json file associated with it.
 *
 * @author Churchill Daniel
 * @version 202635.00
 * @package COMP 10260 Assignment 3
 */
session_start();

$seed = filter_input(INPUT_POST,"seed",FILTER_SANITIZE_SPECIAL_CHARS);
$steps = filter_input(INPUT_POST,"steps",FILTER_VALIDATE_INT);

if($seed == null || $seed == false || $steps == null || $steps == false || $steps <= 0){
    $output = [
        "plant" => "",
        "msg" => "Enter a step and seed, steps must be greater than 0",
        "debug" => "something went wrong"
    ];

    echo json_encode($output);
    exit;
}

$_SESSION['plant']    = $seed;  
$_SESSION['steps']    = $steps;  
$_SESSION['stepCount']  = 0; 

   $output = [
        "plant" => $seed,
        "msg" => "New Seed Planted!",
        "debug" => "seed = $seed, maxSteps = $steps,"
    ];

    echo json_encode($output);

?>
