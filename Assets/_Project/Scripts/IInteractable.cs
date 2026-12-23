public interface IInteractable
{
    // 시선을 맞췄을 때 띄울 안내 문구 (예: "[E] 문 열기")
    string InteractionPrompt { get; }

    // E 키를 눌렀을 때 실행될 실제 동작
    void Interact();
}