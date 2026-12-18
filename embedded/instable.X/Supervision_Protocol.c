#include "Supervision_Protocol.h"
#include "CB_TX1.h"

enum StateReception rcvState;
int msgDecodedFunction;
int msgDecodedPayloadLength;
unsigned char msgDecodedPayload[MAX_PAYLOAD_LENGTH];
int msgDecodedPayloadIndex;


unsigned char CalculateChecksum(int msgFunction, int msgPayloadLength, unsigned char *msgPayload)
{
    unsigned char checksum = SOF;

    checksum ^= (unsigned char)((msgFunction >> 8) & 0xFF);
    checksum ^= (unsigned char)(msgFunction & 0xFF);
    checksum ^= (unsigned char)((msgPayloadLength >> 8) & 0xFF); ;
    checksum ^= (unsigned char)(msgPayloadLength & 0xFF);
    for (int i = 0; i < msgPayloadLength; i++)
    {
        checksum ^= msgPayload[i];
    }
    return checksum;
}

void UartEncodeAndSend(int msgFunction, int msgPayloadLength, unsigned char* msgPayload)
{
    unsigned char message[msgPayloadLength + 6];

    message[0] = SOF;

    message[1] = (unsigned char)((msgFunction >> 8) & 0xFF);
    message[2] = (unsigned char)(msgFunction & 0xFF);

    message[3] = (unsigned char)((msgPayloadLength >> 8) & 0xFF);
    message[4] = (unsigned char)(msgPayloadLength & 0xFF);
    
    for (int i = 0; i < msgPayloadLength; i++)
    {
        message[i+5] = msgPayload[i];
    }

    message[msgPayloadLength + 5] = CalculateChecksum(msgFunction, msgPayloadLength, msgPayload);
    
    SendMessage(message, msgPayloadLength+6);
}

void DecodeMessage(unsigned char c)
{
    unsigned char receivedChecksum;
    unsigned char calculatedChecksum;
    switch (rcvState)
    {
        case Waiting:
            if(c == 0xFE)
            {
                rcvState = FunctionMSB;
            }
        break;

        case FunctionMSB:
            msgDecodedFunction = c<<8;
            rcvState = FunctionLSB;
            break;

        case FunctionLSB:
            msgDecodedFunction |= c;
            rcvState = PayloadLengthMSB;
            break;

        case PayloadLengthMSB:
            msgDecodedPayloadLength = c << 8;
            rcvState = PayloadLengthLSB;
            break;

        case PayloadLengthLSB:
            msgDecodedPayloadLength |= c;
           
            if(msgDecodedPayloadLength > 0 && msgDecodedPayloadLength <= MAX_PAYLOAD_LENGTH)
            {
                msgDecodedPayloadIndex = 0;
                rcvState = Payload;
            }
            else
            {
                rcvState = CheckSum;
            }
            
            break;

        case Payload:
            msgDecodedPayload[msgDecodedPayloadIndex++] = c;
            if( msgDecodedPayloadIndex >= msgDecodedPayloadLength)
            {
                rcvState = CheckSum;
            }
        break;

        case CheckSum:
            receivedChecksum = c;
            calculatedChecksum = CalculateChecksum(msgDecodedFunction, msgDecodedPayloadLength, msgDecodedPayload);
            if (calculatedChecksum == receivedChecksum)
            {
                
            }
            rcvState = Waiting;
            break;

        default:
            rcvState = Waiting;
            break;
    }
}