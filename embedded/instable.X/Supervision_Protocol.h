/* 
 * File:   Supervision_Protocol.h
 * Author: E306-PC3
 *
 * Created on 18 décembre 2026, 14:15
 */

#ifndef SUPERVISION_PROTOCOL_H
#define	SUPERVISION_PROTOCOL_H

#ifdef	__cplusplus
extern "C" {
#endif

#define SOF 0xFE
#define MAX_PAYLOAD_LENGTH 256

unsigned char CalculateChecksum(int msgFunction, int msgPayloadLength, unsigned char *msgPayload);
void UartEncodeAndSend(int msgFunction, int msgPayloadLength, unsigned char* msgPayload);
void DecodeMessage(unsigned char c);

enum StateReception
{
    Waiting,
    FunctionMSB,
    FunctionLSB,
    PayloadLengthMSB,
    PayloadLengthLSB,
    Payload,
    CheckSum
};

#ifdef	__cplusplus
}
#endif

#endif	/* SUPERVISION_PROTOCOL_H */

