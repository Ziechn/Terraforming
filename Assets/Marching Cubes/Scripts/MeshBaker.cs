using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Jobs;

public struct MeshBaker : IJob
{
	// Unity 6.x identifies objects by EntityId instead of an int instance ID.
	// Get it with mesh.GetEntityId().
	EntityId meshID;

	public MeshBaker(EntityId meshID)
	{
		this.meshID = meshID;
	}

	public void Execute()
	{
		Physics.BakeMesh(meshID, convex: false);
	}
}
