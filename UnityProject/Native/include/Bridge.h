#pragma once
#include <stdint.h>
#if defined(_WIN32)
  #if defined(DH_EXPORTS)
    #define DH_API __declspec(dllexport)
  #else
    #define DH_API __declspec(dllimport)
  #endif
#else
  #define DH_API __attribute__((visibility("default")))
#endif
#ifdef __cplusplus
extern "C" {
#endif
// All calls are made on Unity's main thread; registry is not thread safe.
// No C++ strings, STL objects or exceptions cross this C ABI.
typedef struct DhStats {
    int32_t health, maxHealth, damage, level, experience, potions;
} DhStats;
DH_API int32_t dh_version(void);
// kind=0 player, 1 goblin, 2 skeleton, 3 orc, 4 Bronn boss, 5 empowered stalker, 6 drowned anchor, 7 stone golem; handle>0 on success, -1 on error.
DH_API int32_t dh_create(int32_t kind);
DH_API void dh_destroy(int32_t handle);
DH_API int32_t dh_stats(int32_t handle, DhStats* output);
DH_API int32_t dh_attack(int32_t attacker, int32_t target);
DH_API int32_t dh_attack_scaled(int32_t attacker, int32_t target, int32_t percent);
DH_API int32_t dh_damage(int32_t target, int32_t damage);
DH_API int32_t dh_potion(int32_t player);
DH_API int32_t dh_give_potion(int32_t player);
DH_API int32_t dh_add_potion(int32_t player);
DH_API int32_t dh_rest(int32_t player);
DH_API int32_t dh_active_handles(void);
#ifdef __cplusplus
}
#endif
