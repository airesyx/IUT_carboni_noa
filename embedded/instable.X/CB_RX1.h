/* 
 * File:   CB_RX1.h
 * Author: E306-PC3
 *
 * Created on 14 décembre 2026, 11:59
 */

#ifndef CB_RX1_H
#define	CB_RX1_H

#ifdef	__cplusplus
extern "C" {
#endif

#define CBRX1_BUFFER_SIZE 128
    
void CB_RX1_Add(unsigned char value);
unsigned char CB_RX1_Get(void);
unsigned char CB_RX1_IsDataAvailable(void);
int CB_RX1_GetDataSize(void);
int CB_RX1_GetRemainingSize(void);



#ifdef	__cplusplus
}
#endif

#endif	/* CB_RX1_H */

