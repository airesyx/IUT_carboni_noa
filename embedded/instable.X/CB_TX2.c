
#include <xc.h>
#include <stdio.h>
#include <stdlib.h>
#include "CB_TX2.h"

int cbTx2Head;
int cbTx2Tail;
unsigned char cbTx2Buffer[CBTX2_BUFFER_SIZE];
unsigned char isTransmitting = 0;


void SendMessage(unsigned char* message, int length)
{
    unsigned char i=0;
    if(CB_TX2_GetRemainingSize()>length)
    {
        //On peut écrire le message
        for(i=0;i<length;i++){
            CB_TX2_Add(message[i]);
            if(!CB_TX2_IsTranmitting()){
                SendOne();
            }
        }
    }
}

void CB_TX2_Add(unsigned char value)
{
    cbTx2Buffer[cbTx2Head] = value;
    
    if( (cbTx2Head + 1) >= CBTX2_BUFFER_SIZE){
        cbTx2Head = 0;
    }else{
        cbTx2Head += 1;
    }
}

unsigned char CB_TX2_Get(void)
{
    unsigned char value;
    value = cbTx2Buffer[cbTx2Tail];
    cbTx2Tail += 1;
    return value;
}

void __attribute__((interrupt, no_auto_psv)) _U2TXInterrupt(void) {
    IFS0bits.U1TXIF = 0; // clear TX interrupt flag
    if(cbTx2Tail!=cbTx2Head)
    {
        SendOne();
    }
    else{
        isTransmitting = 0;
    }
}

void SendOne()
{
    isTransmitting = 1;
    unsigned char value = CB_TX2_Get();
    U1TXREG = value; // Transmit one character
}

unsigned char CB_TX2_IsTranmitting(void)
{
    return isTransmitting;
}

int CB_TX2_GetDataSize(void)
{
    //return size of data stored in circular buffer
    int dataSize;
    if(cbTx2Head >= cbTx2Tail){
        dataSize = cbTx2Head - cbTx2Tail;
    }else{
        dataSize = CBTX2_BUFFER_SIZE - cbTx2Tail + cbTx2Head;
    }
    return dataSize;
}

int CB_TX2_GetRemainingSize(void)
{
    //return size of remaining size in circular buffer
    int remainingSize;
    remainingSize = CBTX2_BUFFER_SIZE - CB_TX2_GetDataSize();
    return remainingSize;
}