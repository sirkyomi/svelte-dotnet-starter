<script lang="ts">
	import createClient from 'openapi-fetch';
	import type { components, paths } from '$lib/api/v1';
	import { onMount } from 'svelte';
	import { Environment } from '../../environment';
	const client = createClient<paths>({ baseUrl: Environment.API_URL });
	let todos: components['schemas']['Todo'][] = [];
	onMount(async () => {
		const { data, error } = await client.GET('/api/todos');
		todos = data ?? [];
	});
</script>

<h1>Home</h1>
<ul>
	{#each todos as todo}
		<li>{todo.title} {todo.done ? '✔️' : '❌'}</li>
	{/each}
</ul>
