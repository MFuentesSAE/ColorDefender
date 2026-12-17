using DG.Tweening;
using System.Xml.Serialization;
using UnityEngine;

public class MainMenuEnemySequence : MonoBehaviour
{

    [SerializeField]
    private GameObject enemyObject;

    [SerializeField]
    private Animator enemyAnimator;

    [SerializeField]
    private Transform movePoint1, movePoint2, startPoint;

    [SerializeField]
    Vector2 startDelayRange = new Vector2(2, 5);

    [SerializeField]
    Vector2 waitTimeRange = new Vector2(2, 4);

	[SerializeField]
	Vector2 moveTimeRange = new Vector2(2, 3);

    private Sequence sequence;

    private const string MOVE = "Move";
	private const string ROAR = "Attack";
	private const string IDLE = "Idle";
	private const string DISTANCE = "Distance";


	void Start()
    {
        Setup();
        Function();
	}

    private void Function()
    {
        float startDelay = Random.Range(startDelayRange.x, startDelayRange.y);
        float waitTime = Random.Range(waitTimeRange.x, waitTimeRange.y);

		sequence.Kill();
        sequence = DOTween.Sequence();
        sequence.OnComplete(Function);

        sequence.SetDelay(startDelay);

		//Move
		//sequence.Append(enemyObject.transform.DOMove(movePoint1.transform.position, moveTime));
		sequence.AppendInterval(moveTimeRange.x);
		sequence.JoinCallback(()=>enemyAnimator.SetTrigger(MOVE));

        //Roar
        sequence.AppendCallback(() => enemyAnimator.SetTrigger(ROAR));
        sequence.AppendInterval(waitTimeRange.x);
        sequence.AppendCallback(() => enemyAnimator.SetTrigger(IDLE));
		sequence.AppendInterval(waitTime);
		sequence.AppendInterval(moveTimeRange.y);

        //Move2
        //sequence.Append(enemyObject.transform.DOMove(movePoint2.transform.position, moveTime));

		sequence.JoinCallback(() => enemyAnimator.SetTrigger(MOVE));
        sequence.AppendCallback(Setup);
	}

    private void Setup()
    {
		enemyObject.transform.position = startPoint.transform.position;
        enemyAnimator.SetTrigger(IDLE);
	}

    private void UpdateAnimatorDistance(float distance)
    {
		enemyAnimator.SetFloat(DISTANCE, distance);
	}

}
