
/*
 * File:   IO.c
 */

#include <xc.h>
#include "IO.h"
#include "ChipConfig.h"

void InitIO()
{
    //****************************************************************************************************/
    // Declaration des pin Analogiques
    //****************************************************************************************************/
    ANSELA=0;             //Desactivation de toutes entree analogique
    ANSELB=0;             //Desactivation de toutes entree analogique
    ANSELD=0;             //Desactivation de toutes entree analogique
    ANSELC=0;             //Desactivation de toutes entree analogique
    ANSELE=0;             //Desactivation de toutes entree analogique
    ANSELG=0;             //Desactivation de toutes entree analogique

    // Configuration des sorties

    //******* LED ***************************
    _TRISJ6 = 0;  // LED Blanche_1
    _TRISJ5 = 0; //LED Bleue_1
    _TRISJ4 = 0; // LED Orange_1
    _TRISJ11 = 0; // LED Rouge_1
    _TRISH10 = 0; // LED Verte_1
    
    _TRISA0 = 0;  // LED Blanche_2
    _TRISA9 = 0; //LED Bleue_2
    _TRISK15 = 0; // LED Orange_2
    _TRISA10 = 0; // LED Rouge_2
    _TRISH3 = 0; // LED Verte_2
    
    //****** Moteurs ************************

    // Configuration des entrées
    _TRISH0 = 1;
    _TRISH2 = 1;

    /****************************************************************************************************/
    // Gestion des pin remappables
    /****************************************************************************************************/
    UnlockIO(); // On unlock les registres d'entrées/sorties, ainsi que les registres des PPS
    
    //Assignation des remappable pins
    
#if (DEFINED_UART == 1)
    _U1RXR = 78;
    _RP79R = 0b00001;
#elif (DEFINED_UART == 2)
    _U1RXR = 18;
    _RP98R = 0b0001;
#endif
    
    LockIO(); // On lock les registres d'entrées/sorties, ainsi que les registres des PPS
}


void LockIO() {
    asm volatile ("mov #OSCCON,w1 \n"
                "mov #0x46, w2 \n"
                "mov #0x57, w3 \n"
                "mov.b w2,[w1] \n"
                "mov.b w3,[w1] \n"
                "bset OSCCON, #6":: : "w1", "w2", "w3");
}

void UnlockIO() {
    asm volatile ("mov #OSCCON,w1 \n"
                "mov #0x46, w2 \n"
                "mov #0x57, w3 \n"
                "mov.b w2,[w1] \n"
                "mov.b w3,[w1] \n"
                "bclr OSCCON, #6":: : "w1", "w2", "w3");
}
