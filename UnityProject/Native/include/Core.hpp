#pragma once
#include <algorithm>
#include <cstddef>
#include <string>
#include <vector>

namespace dh {
struct Potion { int healing = 40; };
template <typename T, std::size_t Capacity>
class Inventory {
public:
    bool add(T item) {
        if (items_.size() >= Capacity) return false;
        items_.push_back(item);
        return true;
    }
    bool take(T& item) {
        if (items_.empty()) return false;
        item = items_.back(); items_.pop_back(); return true;
    }
    std::size_t size() const { return items_.size(); }
private:
    std::vector<T> items_;
};
class Character {
public:
    Character(std::string name, int hp, int damage);
    virtual ~Character() = default;
    int health() const { return hp_; }
    int maxHealth() const { return maxHp_; }
    int damage() const { return damage_; }
    bool alive() const { return hp_ > 0; }
    int takeDamage(int amount);
    int heal(int amount);
protected:
    std::string name_;
    int hp_, maxHp_, damage_;
};
class Player final : public Character {
public:
    Player();
    int usePotion();
    bool givePotion();
    bool addPotion() { return potions_.add({40}); }
    int potions() const { return static_cast<int>(potions_.size()); }
private:
    Inventory<Potion, 8> potions_;
};
class Monster final : public Character {
public:
    explicit Monster(int type);
};
class EmpoweredMonster final : public Character {
public:
    explicit EmpoweredMonster(int variant);
};
class BronnBoss final : public Character {
public:
    BronnBoss() : Character("Bronn", 360, 14) {}
};
class Combat {
public:
    static int strike(Character& attacker, Character& target);
    static int strikeScaled(Character& attacker, Character& target, int percent);
};
} // namespace dh
