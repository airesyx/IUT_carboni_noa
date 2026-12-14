/* 
 * File:   CB_TX1.h
 * Author: E306-PC3
 *
 * Created on 27 novembre 2026, 09:27
 */

#ifndef CB_TX1_H
#define	CB_TX1_H

#ifdef	__cplusplus
extern "C" {
#endif

#define CBTX1_BUFFER_SIZE 128
    
void SendMessage(unsigned char* message, int length);
void CB_TX1_Add(unsigned char value);
unsigned char CB_TX1_Get(void);
void SendOne();
unsigned char CB_TX1_IsTranmitting(void);
int CB_TX1_GetRemainingSize(void);
int CB_TX1_GetDataSize(void);

#ifdef	__cplusplus
}
#endif

#endif	/* CB_TX1_H */

