#include "Core.hpp"
#include <stdexcept>
#include <utility>
namespace dh {
Character::Character(std::string name, int hp, int damage)
    : name_(std::move(name)), hp_(hp), maxHp_(hp), damage_(damage) {
    if (hp <= 0 || damage < 0) throw std::invalid_argument("invalid character stats");
}
int Character::takeDamage(int amount) {
    if (amount <= 0 || !alive()) return 0;
    const int actual = std::min(hp_, amount); hp_ -= actual; return actual;
}
int Character::heal(int amount) {
    if (amount <= 0 || !alive()) return 0;
    const int actual = std::min(maxHp_ - hp_, amount); hp_ += actual; return actual;
}
Player::Player() : Character("Hero", 100, 10) {
    for (int i = 0; i < 3; ++i) addPotion();
}
bool Player::givePotion() {
    if (!alive()) return false;
    Potion potion; return potions_.take(potion);
}
int Player::usePotion() {
    if (!alive() || health() == maxHealth()) return 0;
    Potion potion;
    return potions_.take(potion) ? heal(potion.healing) : 0;
}
Monster::Monster(int type)
    : Character(type == 0 ? "Goblin" : type == 1 ? "Skeleton" : "Orc",
                type == 0 ? 50 : type == 1 ? 70 : 100,
                type == 0 ? 5 : type == 1 ? 7 : 10) {
    if (type < 0 || type > 2) throw std::invalid_argument("unknown monster type");
}
EmpoweredMonster::EmpoweredMonster(int variant)
    : Character(variant==0?"Reed stalker":variant==1?"Drowned anchor":"Stone golem",variant==0?65:91,variant==0?7:9) {
    if(variant<0||variant>2) throw std::invalid_argument("unknown empowered monster type");
}
int Combat::strike(Character& attacker, Character& target) {
    return strikeScaled(attacker, target, 100);
}
int Combat::strikeScaled(Character& attacker, Character& target, int percent) {
    if (&attacker == &target || !attacker.alive() || !target.alive() || percent < 0 || percent > 200) return 0;
    return target.takeDamage(attacker.damage() * percent / 100);
}
} // namespace dh
