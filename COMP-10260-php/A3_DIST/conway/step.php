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

if(!isset($_SESSION['bits']) || !is_array($_SESSION['bits']) || count($_SESSION['bits']) === 0){
    echo json_encode([
        'bits'  => [],
        'msg'   => 'No board has been stored yet.',
        'debug' => 'Session has no "bits" entry.',
    ]);
    exit;
}

/**
 * Counts the live neighbours of a single cell on the board. A cell has at most
 * eight adjacent cells, and any neighbour that would fall outside the bounds of
 * the board is treated as dead cell.
 *
 * @param array $bits The two dimensional array of integer 0's and 1's holding the current state of the board. It is only read from, never written to.
 * @param integer $r The row index of the cell whose neighbours are being counted, from 0 up to $rows - 1.
 * @param integer $c The column index of the cell whose neighbours are being counted, from 0 up to $cols - 1.
 * @param integer $rows The total number of rows in $bits, used to discard neighbours that would sit above or below the board.
 * @param integer $cols The total number of columns in every row of $bits, used to discard neighbours that would sit left or right of the board.
 * @return An integer from 0 to 8 giving the number of live neighbours surrounding the cell. The cell at [$r][$c] is never included in its own count.
 */
function countNeighbours( $bits,  $r,  $c,  $rows,  $cols)
{
    $count = 0;
    for ($dr = -1; $dr <= 1; $dr++) {
        for ($dc = -1; $dc <= 1; $dc++) {
            if ($dr === 0 && $dc === 0) {
                continue; 
            }
            $nr = $r + $dr;
            $nc = $c + $dc;
            if ($nr >= 0 && $nr < $rows && $nc >= 0 && $nc < $cols) {
                $count += $bits[$nr][$nc];
            }
        }
    }
    return $count;
}

$current = $_SESSION['bits'];
$rows    = count($current);
$cols    = count($current[0]);

$next  = [];
$alive = 0;

for ($r = 0; $r < $rows; $r++) {
    $next[$r] = [];
    for ($c = 0; $c < $cols; $c++) {
        $neighbours = countNeighbours($current, $r, $c, $rows, $cols);

        if ($current[$r][$c] === 1) {
            // Live cell survives with two or three live neighbours.
            $next[$r][$c] = ($neighbours === 2 || $neighbours === 3) ? 1 : 0;
        } else {
            // Dead cell comes to life with exactly three live neighbours.
            $next[$r][$c] = ($neighbours === 3) ? 1 : 0;
        }

        $alive += $next[$r][$c];
    }
}

 
$_SESSION['bits'] = $next;

echo json_encode([
    'bits'  => json_encode($next),
    'msg'   => 'Step complete.',
    'debug' => "Stepped a $rows x $cols board; $alive cells alive.",
]);

?>
