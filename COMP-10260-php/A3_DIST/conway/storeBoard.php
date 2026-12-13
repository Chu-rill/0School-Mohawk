<?php
// I Churchill Daniel, 000983683, certify that this material is my original work.
// No other person's work has been used without suitable acknowledgment and I have not made my work available to anyone else.
/**
 * Accepts a GET parameter "bits" containing 0 and 1's
 * a json file associated with it.
 *
 * @author Churchill Daniel
 * @version 202635.00
 * @package COMP 10260 Assignment 3
 */
session_start();

$data = filter_input(INPUT_POST,"bits",FILTER_UNSAFE_RAW);

if($data == null){
    $output = [
        "msg" => "Invalid Input",
        "debug" => "Did not get data from the user"
    ];
    echo json_encode($output);
}

$bits = json_decode($data,true);
$row = 0;
$col = 0;
$success = false;

for($i = 0; $i < count($bits); $i++){
    $row++;
    for($j = 0; $j < count($bits[$i]); $j++){
        $col++;
        if($bits[$i][$j] === 0 || $bits[$i][$j] === 1){
            $success = true;
        }
    }
}


if($success){
    $output = [
        "msg" => "Success",
        "debug" => "Data is valid and stored"
    ];
    echo json_encode($output);
    $_SESSION['bits'] = $bits;
}else{
    $output = [
        "msg" => "Failed",
        "debug" => "Invalid Data"
    ];
    echo json_encode($output);
}

?>
