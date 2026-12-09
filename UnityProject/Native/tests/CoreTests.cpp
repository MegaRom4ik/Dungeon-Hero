#include "Core.hpp"
#include "Bridge.h"
#include <functional>
#include <iostream>
#include <stdexcept>
#include <vector>
void check(bool ok) { if (!ok) throw std::runtime_error("check failed"); }
int main() {
    using namespace dh;
    const std::vector<std::pair<const char*, std::function<void()>>> tests{
        {"give potion consumes without healing", [] {Player p;check(p.givePotion()&&p.potions()==2&&p.health()==100);p.takeDamage(30);check(p.givePotion()&&p.potions()==1&&p.health()==70);check(p.givePotion()&&p.potions()==0&&!p.givePotion()&&p.health()==70);}},
        {"give potion cannot revive or change other inventories", [] {Player p;p.takeDamage(100);check(!p.givePotion()&&p.potions()==3);int h=dh_create(0),m=dh_create(1);DhStats s{};check(dh_give_potion(h)==1&&dh_stats(h,&s)==0&&s.potions==2&&s.health==100);check(dh_give_potion(m)==-1&&dh_give_potion(-1)==-1);check(dh_give_potion(h)==1&&dh_give_potion(h)==1&&dh_give_potion(h)==0);dh_destroy(h);dh_destroy(m);check(dh_active_handles()==0);}},
        {"empowered monster stats and polymorphic damage", [] {Player p;for(int k=0;k<3;k++){EmpoweredMonster m(k);check(m.health()==(k==0?65:91)&&m.damage()==(k==0?7:9));check(Combat::strike(m,p)==(k==0?7:9));}Monster original(1);BronnBoss b;check(original.health()==70&&original.damage()==7&&b.health()==360&&b.damage()==14);}},
        {"empowered bridge profiles and death", [] {int p=dh_create(0);for(int k=5;k<=7;k++){int h=dh_create(k);DhStats s{};check(h>0&&dh_stats(h,&s)==0&&s.health==(k==5?65:91)&&s.damage==(k==5?7:9));while(s.health>0){check(dh_attack(p,h)>0);dh_stats(h,&s);}check(dh_attack(p,h)==0);dh_destroy(h);}dh_destroy(p);check(dh_active_handles()==0);}},
        {"boss stats and scaled punish", [] {Player p;BronnBoss b;check(b.health()==360&&b.damage()==14);check(Combat::strikeScaled(p,b,60)==6);check(Combat::strikeScaled(p,b,160)==16);check(Combat::strikeScaled(p,b,-1)==0&&Combat::strikeScaled(p,b,201)==0);}},
        {"scaled boss kill only deals remaining health", [] {Player p;BronnBoss b;b.takeDamage(350);check(Combat::strikeScaled(p,b,160)==10&&p.maxHealth()==100&&p.damage()==10);check(Combat::strikeScaled(p,b,160)==0);}},
        {"bridge boss extension", [] {int p=dh_create(0),b=dh_create(4);DhStats s{};check(dh_stats(b,&s)==0&&s.maxHealth==360);check(dh_attack_scaled(p,b,160)==16);check(dh_attack_scaled(-1,b,100)==-1);dh_destroy(p);dh_destroy(b);check(dh_active_handles()==0);}},
        {"multiple kills keep the hero base stats", [] {Player p;p.takeDamage(65);for(int i=0;i<5;++i){Monster m(0);while(m.alive())Combat::strike(p,m);check(p.health()==35);}check(p.maxHealth()==100&&p.damage()==10);}},
        {"scaled boss kill never heals", [] {Player p;BronnBoss b;p.takeDamage(65);b.takeDamage(350);Combat::strikeScaled(p,b,160);check(p.health()==35&&p.maxHealth()==100&&p.damage()==10);}},
        {"original hero stats", [] { Player p; check(p.health()==100 && p.damage()==10 && p.potions()==3); }},
        {"original monster archetypes", [] { Monster g(0),s(1),o(2); check(g.health()==50 && s.damage()==7 && o.health()==100); }},
        {"health cannot go below zero", [] { Player p; check(p.takeDamage(999)==100 && p.health()==0); }},
        {"negative damage rejected", [] { Player p; check(p.takeDamage(-4)==0 && p.health()==100); }},
        {"healing capped", [] { Player p; p.takeDamage(10); check(p.heal(40)==10 && p.health()==100); }},
        {"negative healing rejected", [] { Player p; check(p.heal(-5)==0 && p.health()==100); }},
        {"potion preserves full health inventory", [] { Player p; check(p.usePotion()==0 && p.potions()==3); }},
        {"potion heals forty", [] { Player p; p.takeDamage(60); check(p.usePotion()==40 && p.health()==80 && p.potions()==2); }},
        {"potion exhaustion", [] { Player p; for(int i=0;i<3;++i) {p.takeDamage(30);p.usePotion();} p.takeDamage(5);check(p.usePotion()==0); }},
        {"dead hero cannot revive", [] { Player p;p.takeDamage(100);check(p.heal(30)==0 && p.usePotion()==0 && p.potions()==3); }},
        {"dead attacker cannot strike", [] { Player p;Monster m(0);p.takeDamage(100);check(Combat::strike(p,m)==0 && m.health()==50); }},
        {"self attack rejected", [] { Player p;check(Combat::strike(p,p)==0 && p.health()==100); }},
        {"generic inventory capacity and empty access", [] {Inventory<int,2> inv;int x=0;check(!inv.take(x));check(inv.add(1)&&inv.add(2)&&!inv.add(3));check(inv.take(x)&&x==2&&inv.size()==1);}},
        {"bridge stats layout and actual calls", [] {check(sizeof(DhStats)==24 && dh_version()==1);const int p=dh_create(0),m=dh_create(1);check(p>0&&m>0);check(dh_attack(p,m)==10);DhStats s{};check(dh_stats(m,&s)==0&&s.health==40);dh_damage(p,45);check(dh_potion(p)==40);check(dh_rest(p)==5);dh_destroy(p);dh_destroy(m);}},
        {"invalid handles are safe", [] {DhStats s{};check(dh_stats(-1,&s)==-1&&dh_attack(-1,0)==-1&&dh_potion(-1)==-1);check(dh_create(9)==-1);dh_destroy(-1);}},
        {"stale handles never reused", [] {const int p=dh_create(0);dh_destroy(p);const int q=dh_create(0);DhStats s{};check(q!=p&&dh_stats(p,&s)==-1);dh_destroy(q);}},
        {"bridge keeps fixed stats after kills", [] {const int p=dh_create(0),m=dh_create(3);for(int i=0;i<15;++i)dh_attack(p,m);DhStats s{};check(dh_stats(p,&s)==0&&s.level==1&&s.experience==0&&s.maxHealth==100&&s.damage==10);dh_destroy(m);dh_destroy(p);check(dh_active_handles()==0);}}
    };
    int failed=0;
    for(const auto& t:tests)try {t.second();std::cout<<"PASS "<<t.first<<'\n';}catch(...){++failed;std::cerr<<"FAIL "<<t.first<<'\n';}
    std::cout<<tests.size()-failed<<"/"<<tests.size()<<" passed\n";return failed?1:0;
}
