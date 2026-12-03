using UnityEngine;

public class InheritPractice : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [ContextMenu("상속 실습")]
    void UseItems()
    {
        Item stone = new Item();
        stone.name = "돌";
        Potion potion = new Potion();
        potion.name = "빨간 물약";
        potion.heal = 30;
        stone.Use();
        potion.Use();
    }

}
