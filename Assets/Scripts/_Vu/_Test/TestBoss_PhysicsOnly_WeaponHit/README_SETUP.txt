TestBoss_PhysicsOnly_WeaponHit

Muc tieu:
- Boss chi la body vat ly: Rigidbody2D + Collider2D.
- Boss khong tu di chuyen, khong set velocity.
- Vu khi/hitbox cua Boss tac dong den Player bang damage va optional knockback.

Setup trong Unity:
1. Copy cac file .cs nay de len file Boss cu.
2. Boss GameObject:
   - Rigidbody2D
   - Collider2D
   - _TestBossController
   - Co the go _TestBossMovement neu khong can FeatureBase.
3. Weapon child object:
   - Collider2D, bat Is Trigger
   - SwordCollisionHandler
   - Optional AutoRotate neu muon weapon quay de test
4. SwordCollisionHandler:
   - damage: mau tru moi hit
   - playerLayer: set layer cua Player neu muon loc chinh xac; de None/0 thi hit moi layer co _TestPlayerController
   - hitCooldown: thoi gian cach nhau giua cac lan damage
   - applyKnockback/knockbackForce: bat/tat va do manh day Player
5. Player can co:
   - _TestPlayerController
   - _TestPlayerHurt
   - Rigidbody2D
   - Collider2D
