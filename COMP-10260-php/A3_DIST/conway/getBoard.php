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


if(!isset($_SESSION['bits']) || !is_array($_SESSION['bits'])){
    echo json_encode([
        'bits'  => [],
        'msg'   => 'No board has been stored yet.',
        'debug' => 'Session has no "bits" entry.',
    ]);
    exit;
}

$bits = $_SESSION['bits'];

echo json_encode([
    'bits'  => json_encode($bits),
    'msg'   => 'Board retrieved.',
    'debug' => 'Returned a ' . count($bits) . ' x ' . count($bits[0] ?? []) . ' board.',
]);
?>
