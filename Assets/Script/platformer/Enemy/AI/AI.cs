using System.Collections.Generic;
using UnityEngine;

public interface AI  
{
	void update();
	
	void onTriggerEnter2D(Collider2D col);
	void onTriggerStay2D(Collider2D col);
	void onTriggerExit2D(Collider2D col);
}
