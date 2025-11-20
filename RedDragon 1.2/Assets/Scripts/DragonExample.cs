using UnityEngine;

public class DragonExample : MonoBehaviour
{
    private Animator anim;

    int IdleSimple;
    int IdleAgressive;
    int IdleRestless;
    int Walk;
    int BattleStance;
    int Bite;
    int Drakaris;
    int FlyingFWD;
    int FlyingAttack;
    int Hover;
    int Lands;
    int TakeOff;
    int Die;

    void Start()
    {
        anim = GetComponent<Animator>();

        IdleSimple = Animator.StringToHash("IdleSimple");
        IdleAgressive = Animator.StringToHash("IdleAgressive");
        IdleRestless = Animator.StringToHash("IdleRestless");
        Walk = Animator.StringToHash("Walk");
        BattleStance = Animator.StringToHash("BattleStance");
        Bite = Animator.StringToHash("Bite");
        Drakaris = Animator.StringToHash("Drakaris");
        FlyingFWD = Animator.StringToHash("FlyingFWD");
        FlyingAttack = Animator.StringToHash("FlyingAttack");
        Hover = Animator.StringToHash("Hover");
        Lands = Animator.StringToHash("Lands");
        TakeOff = Animator.StringToHash("TakeOff");
        Die = Animator.StringToHash("Die");

        // 🔥 EL DRAGÓN EMPIEZA EN VUELO
        SetOnly(FlyingFWD);
    }

    // Función para activar solo una animación y apagar todas las demás
    void SetOnly(int animHash)
    {
        anim.SetBool(IdleSimple, false);
        anim.SetBool(IdleAgressive, false);
        anim.SetBool(IdleRestless, false);
        anim.SetBool(Walk, false);
        anim.SetBool(BattleStance, false);
        anim.SetBool(Bite, false);
        anim.SetBool(Drakaris, false);
        anim.SetBool(FlyingFWD, false);
        anim.SetBool(FlyingAttack, false);
        anim.SetBool(Hover, false);
        anim.SetBool(Lands, false);
        anim.SetBool(TakeOff, false);
        anim.SetBool(Die, false);

        anim.SetBool(animHash, true);
    }
}
