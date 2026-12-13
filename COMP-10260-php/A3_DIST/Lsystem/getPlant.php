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

if (!isset($_SESSION['plant']) || $_SESSION['plant'] === '' || !isset($_SESSION['steps'])){
  $output = [
        "plant" => "",
        "msg" => "No data",
        "debug" => "no plant or seed found in the sesson"
    ];

    echo json_encode($output);
    exit;
}

  $output = [
        "plant" => $_SESSION['plant'],
        "msg" => "Plant gotten",
        "debug" => 'plant length = ' . strlen($_SESSION['plant']) . ' stepCount '
                    . $_SESSION['stepCount'] . ' maxSteps ' .$_SESSION['steps']   
    ];

    echo json_encode($output);
?>
