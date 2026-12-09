#include "Bridge.h"
#include "Core.hpp"
#include <limits>
#include <memory>
#include <unordered_map>
namespace {
std::unordered_map<int32_t, std::unique_ptr<dh::Character>> characters;
int32_t nextHandle = 1;
dh::Character* find(int32_t h) {
    const auto it = characters.find(h);
    return it == characters.end() ? nullptr : it->second.get();
}
dh::Player* player(int32_t h) { return dynamic_cast<dh::Player*>(find(h)); }
}
int32_t dh_version() { return 1; }
int32_t dh_create(int32_t kind) {
    try {
        if (kind < 0 || kind > 7 || nextHandle == std::numeric_limits<int32_t>::max()) return -1;
        std::unique_ptr<dh::Character> character;
        if (kind == 0) character = std::make_unique<dh::Player>();
        else if (kind >= 5) character = std::make_unique<dh::EmpoweredMonster>(kind - 5);
        else if (kind == 4) character = std::make_unique<dh::BronnBoss>();
        else character = std::make_unique<dh::Monster>(kind - 1);
        const auto h = nextHandle++;
        characters.emplace(h, std::move(character)); return h;
    } catch (...) { return -1; }
}
void dh_destroy(int32_t h) { characters.erase(h); }
int32_t dh_stats(int32_t h, DhStats* out) {
    const auto* c = find(h);
    if (!c || !out) return -1;
    const auto* p = dynamic_cast<const dh::Player*>(c);
    // Keep the legacy level/experience slots for existing Unity callers.
    *out = {c->health(), c->maxHealth(), c->damage(), p ? 1 : 0, 0,
            p ? p->potions() : 0}; return 0;
}
int32_t dh_attack(int32_t a, int32_t t) {
    auto* attacker = find(a); auto* target = find(t);
    return attacker && target ? dh::Combat::strike(*attacker, *target) : -1;
}
int32_t dh_attack_scaled(int32_t a, int32_t t, int32_t percent) {
    auto* attacker=find(a); auto* target=find(t);
    return attacker && target ? dh::Combat::strikeScaled(*attacker,*target,percent) : -1;
}
int32_t dh_damage(int32_t h, int32_t amount) {
    auto* c = find(h); return c ? c->takeDamage(amount) : -1;
}
int32_t dh_potion(int32_t h) { auto* p = player(h); return p ? p->usePotion() : -1; }
int32_t dh_give_potion(int32_t h) { auto* p = player(h); return p ? (p->givePotion() ? 1 : 0) : -1; }
int32_t dh_add_potion(int32_t h) { auto* p = player(h); return p ? (p->addPotion() ? 1 : 0) : -1; }
int32_t dh_rest(int32_t h) { auto* p = player(h); return p ? p->heal(30) : -1; }
int32_t dh_active_handles() { return static_cast<int32_t>(characters.size()); }
